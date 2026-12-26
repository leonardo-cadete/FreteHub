# Decisões

Registro das escolhas do projeto e dos motivos, escrito à medida que a solução avança.

## Fronteiras

**`Contracts` é o único projeto que os contextos têm em comum.**
Ele guarda os eventos de integração e, na pasta `Comum`, o pouco que todos precisam fazer igual: os três erros de aplicação, os papéis e as políticas, a paginação e a mensagem do outbox.
Isso vai além de "só eventos". A alternativa era repetir o mesmo código em três lugares, com o risco de o outbox de um contexto se comportar diferente do outro. Não há regra de negócio ali.

**Os tipos de veículo e de carga ficam nos contratos.**
São vocabulário publicado: aparecem nos eventos e valem igual em quem publica e em quem consome. Um enum por contexto só criaria conversões entre cópias idênticas.

## Estilo de domínio

**Frota é anêmica.**
Ela guarda e divulga dados, e suas regras cabem na validação de entrada e em um índice único. Um agregado rico aqui seria cerimônia. Os handlers usam o `DbContext` direto, sem repositório.

**Cargas é rica.**
A carga tem um ciclo de vida, e cada mudança tem regra. O agregado `Carga` é o único que muda o próprio status: não há `set` público, então nenhum handler consegue levar uma carga a um estado proibido.
Peso, volume, coordenada, local e janela são value objects. Um valor inválido nem chega a existir.
Os commands dependem de `IRepositorioDeCargas`, o que permite testá-los com dublê. As consultas leem direto do banco, sem repositório, porque não há regra a proteger na leitura.

**Alocação é rica.**
O veículo sabe se uma carga cabe (`Reservar`), e a alocação é a única que devolve capacidade (`Cancelar` e `Encerrar`, que terminam no mesmo código). Os três caminhos que liberam espaço usam essa regra, em vez de repeti-la.
A alocação guarda o que reservou e devolve exatamente isso, sem depender do cadastro atual.

## Eventos

**O outbox fica no schema de cada contexto.**
O evento é gravado na mesma transação da mudança que o originou: ou os dois existem, ou nenhum.

**Um despachante por contexto entrega os eventos em segundo plano.**
Ele lê os pendentes com `FOR UPDATE SKIP LOCKED`, então várias instâncias da API dividem o trabalho sem esperar uma pela outra.
Se a API cair depois de entregar e antes de confirmar, o evento sai de novo. É por isso que todo consumidor precisa aceitar repetição.

**A falha de um evento não segura os outros.**
Ele é reagendado com espera crescente, de 2 segundos até 5 minutos. Depois de 10 tentativas deixa de ser tentado e fica no outbox com o último erro, para alguém examinar.
A consequência é que a ordem de entrega não é garantida, e os consumidores não contam com ela.

**Cada evento é confirmado em separado.**
Isso isola as falhas, ao custo de uma gravação em disco por evento. Medi cerca de 150 eventos por segundo por instância no Docker local, o bastante para este volume. Consumir em lotes seria o próximo passo.

**O identificador de correlação acompanha o evento.**
Ele é gravado no outbox com o evento, e o despachante o restaura antes de entregar. Uma busca no log mostra o pedido e o que ele causou nos outros contextos, mesmo que a entrega aconteça minutos depois.
Fica em uma coluna do outbox, e não no conteúdo do evento, porque diz respeito ao transporte e não ao negócio.

**Todo evento precisa ter consumidor, e o compilador cobra.**
O Mediator descarta em silêncio um evento que não conhece. Com os contratos registrados nele, um evento sem consumidor passa a ser erro de compilação.

**O evento leva o retrato completo do veículo e uma versão crescente.**
Quem consome não precisa ter visto os eventos anteriores. Basta aplicar o retrato de maior versão, então duplicados e atrasados deixam de ser problema.
A mesma versão protege a Frota: de duas alterações simultâneas, a que perde recebe 409 em vez de apagar a outra em silêncio.

**A Alocação guarda cópias locais, só com o que usa para decidir.**
Do veículo: tipo, capacidade, posição e se está ativo. Da carga: tipo, peso, volume e origem. Placa, cidade e janela de coleta ficam de fora.
A cópia tem um pequeno atraso. Uma carga recém-publicada ainda não existe para a Alocação até o evento ser entregue, em geral em menos de um segundo.

**O fim da carga pode chegar antes da publicação.**
Os três eventos da carga trazem o mesmo retrato. Se o cancelamento ou a entrega chegar primeiro, a cópia já nasce encerrada, e a publicação atrasada não a reabre.

**A carga reconhece avisos repetidos e atrasados pelo número da alocação.**
Uma carga pode ser alocada, desalocada e realocada. O `alocacaoId` diz qual é a alocação, mas não qual é a mais nova. Por isso cada alocação da mesma carga também recebe um número crescente:

| Aviso que chega | O que a carga faz |
|---|---|
| Confirmação de número maior que o último conhecido | Passa a Alocada |
| Confirmação de número igual ou menor | Ignora: é repetida ou atrasada |
| Cancelamento de número menor que o último conhecido | Ignora: é de uma alocação anterior |
| Cancelamento do número atual ou maior | Volta a Publicada e anota o número, e a confirmação atrasada perde o efeito |
| Qualquer um, com a carga entregue ou cancelada | Ignora: são estados finais |

Um teste aplica os avisos em todas as ordens possíveis, cada um duas vezes, e o estado final é sempre o mesmo.

## Concorrência

**A reserva bloqueia a carga e depois o veículo, por um instante (`SELECT … FOR UPDATE`).**
Quem chega depois espera poucos milissegundos, lê a ocupação já atualizada e só então decide. A soma nunca passa do limite, e só recebe 409 quem de fato não coube.

| Alternativa | Por que não |
|---|---|
| Token otimista | Com muitos pedidos no mesmo veículo, quase todos colidem. Ou o cliente recebe 409 com espaço livre, ou a API repete a tentativa várias vezes |
| `UPDATE` atômico com condição | É rápido, mas leva a regra de capacidade para o SQL, fora do domínio |
| Trava em memória | Só funciona com uma instância da API |

O custo é que quem espera ocupa uma conexão com o banco. A transação é curta e não faz nada além de ler e gravar.

**A ordem é sempre carga, depois veículo.**
Alocar, cancelar e os avisos de cancelamento e entrega seguem a mesma ordem. Dois pedidos nunca ficam um à espera do outro.
O bloqueio da carga protege a regra de uma alocação ativa por carga; o do veículo protege a capacidade.

**O banco tem uma segunda barreira.**
Um índice único parcial recusa duas alocações ativas para a mesma carga, mesmo que um defeito no código deixe passar.

**Os testes disputam de verdade.**
50 cargas simultâneas em um veículo onde cabem 10 dão exatamente 10 alocações e 40 respostas 409, tanto no limite de peso quanto no de volume. Sem qualquer um dos dois bloqueios, os testes falham.
Também disputei 200 cargas contra duas instâncias da API no Docker: 10 alocadas, 190 recusadas, em 1,3 segundo.

**O limite do bloqueio são as conexões, e não a conta.**
O teste de carga (`docker compose run --rm k6`) põe muitos operadores atrás de um veículo em que cabem 100 cargas. Em todas as execuções entraram exatamente 100, sem nenhum erro. O que muda é a espera:

| Operadores | Cargas | Disputa inteira | Resposta a quem disputa | Resposta a quem só consulta outra coisa |
|---|---|---|---|---|
| 40 | 1.000 | 2,8 s | 73 ms | 3 ms |
| 200 | 1.000 | 2,5 s | 395 ms | 319 ms |
| 1.000 | 1.000 | 3,1 s | 1,9 s | 1,9 s |
| 2.000 | 2.000 | 5,7 s | 3,1 s | 3,7 s |
| 3.000 | 3.000 | 7,6 s | 4,0 s | 4,2 s |

As respostas são medianas. Cada linha é o resultado central de três execuções, menos a última, que rodou uma vez. API, banco e k6 dividiam a mesma máquina.

A última coluna mostra o custo real do desenho. Cada instância da API tem 50 conexões com o banco, e quem espera pelo veículo segura uma. Quando a fila passa disso, até quem não disputa nada espera por uma conexão. Com o limite em 400, os mesmos 200 operadores deixam a consulta de fora em 3 ms, o que confirma a causa.

Quem espera mais de 15 segundos por uma conexão recebe 500. Não cheguei a esse ponto com 3.000 operadores. Provoquei a falha reduzindo a espera para 2 segundos, e mesmo com a maioria dos pedidos em erro entraram exatamente 100 cargas: falta resposta, mas a capacidade continua certa.

**Repetir a alocação é reconhecido antes dos filtros.**
Do contrário, repetir a chamada com o veículo já cheio devolveria 409 para uma carga que está alocada nele.

**Cargas usa controle otimista.**
Dois pedidos sobre a mesma carga são raros, então não vale a pena bloquear. O `xmin`, coluna que o Postgres muda a cada gravação, denuncia quem leu um estado que já não vale.
Ao cancelar ou entregar, quem perde relê a carga e decide de novo. Assim, dois cliques simultâneos em cancelar recebem 200, como duas chamadas em sequência.

**Uma instância atualiza o banco, e as outras esperam.**
O bloqueio do EF Core é solto entre uma migration e a seguinte, e duas instâncias subindo juntas em um banco vazio colidiam. Uma trava do Postgres (`pg_advisory_lock`) cobre a atualização inteira.

## Veículos com alocações ativas

**Inativar um veículo mantém as alocações dele.**
O veículo só deixa de receber novas. A carga pode já estar a caminho, e cancelar em silêncio deixaria o embarcador sem transporte por uma mudança de cadastro. Se for preciso, o operador cancela a alocação.

**Reduzir a capacidade abaixo do reservado é aceito.**
A Frota não conhece as reservas e não teria como recusar. As alocações continuam, e o veículo só volta a receber cargas quando houver espaço.

**Trocar o tipo do veículo também é aceito.**
O motivo é o mesmo: a Frota não sabe o que ele leva. As alocações continuam, mesmo que a carga não combine com o tipo novo, e só as próximas seguem o tipo novo. Se for preciso, o operador cancela a alocação.

**Cancelar ou entregar a carga não gera aviso de volta.**
A Alocação libera o veículo e não publica `AlocacaoCancelada`: foi de Cargas que a mudança veio, e lá o estado já é final.

## Recomendação

**Cada filtro eliminatório é definido uma vez e usado de duas formas.**
É uma expressão no domínio. Na recomendação, o EF a traduz para SQL e o banco elimina os veículos. Na alocação, a mesma expressão é conferida sobre o veículo bloqueado. As duas nunca discordam sobre quem pode levar a carga.

**Cada veículo eliminado conta no primeiro filtro que o barrou.**
A ordem é ativo, tipo e capacidade. Assim a soma dos eliminados com os candidatos dá o total analisado. As contagens e a leitura usam o mesmo instante do banco (`REPEATABLE READ`), então a conta fecha mesmo com alocações acontecendo.

**Os candidatos são lidos um a um, e só os melhores ficam na memória.**
As notas são calculadas em C#, onde são fáceis de ler e testar, e não em SQL.
A consulta projeta cada veículo em um `Candidato`, só com o que os critérios usam: id, capacidade, ocupação e posição. Recomendar é leitura, então o motor não recebe o agregado, que sabe reservar.
A carga é a exceção: é um registro só, e o agregado diz se ela ainda está aberta e quais filtros se aplicam.

**O motor não conhece os critérios.**
Cada um implementa `ICriterioDeScore` e devolve nota e explicação. Um critério novo é uma classe, uma linha de registro no `ModuloAlocacao` e um peso na configuração.

**Os pesos ficam na configuração e são conferidos na subida.**
Estão em `Recomendacao:Pesos` e podem ser trocados por variável de ambiente. Critério sem peso, nome errado ou peso negativo impedem a API de subir: melhor do que recomendar errado em silêncio.

**A nota final é a média das notas exibidas.**
As notas são arredondadas para duas casas antes da média, então quem refizer a conta chega ao mesmo número. O empate é decidido sobre a nota já arredondada, e vence o menor `veiculoId`.

**A distância é em linha reta (Haversine).**
Rota por estrada exigiria um serviço externo. Para ordenar candidatos em um raio de 500 km, a aproximação basta.

**O índice segue o espaço livre.**
Ele cobre tipo, peso livre e volume livre, só dos veículos ativos. O custo é uma atualização de índice a cada reserva. Tempo mediano de resposta para a carga seca `c0000000-0000-0000-0000-000000000003`, medido no Docker local logo após o seed. Para chegar a 100.000, a mesma frota foi repetida 20 vezes:

| Veículos | Candidatos | Tempo |
|---|---|---|
| 5.000 | 2.691 | 23 ms |
| 100.000 | 53.820 | 153 ms |

**A recomendação não reserva nada.**
Entre recomendar e alocar, outro operador pode ocupar o espaço. Por isso a alocação confere tudo de novo.
Uma carga já alocada também aceita recomendação, para o operador comparar antes de trocar. Uma carga cancelada ou entregue devolve 422.

## Alocação automática

**A escolha é feita antes, sem bloquear nada.**
Dar nota aos candidatos leva mais tempo do que reservar. Com a carga bloqueada enquanto isso, quem quisesse cancelá-la ou alocá-la à mão esperaria junto.
O preço é que a escolha pode envelhecer. Por isso cada tentativa confere o veículo de novo, já bloqueado.

**Cada tentativa tem a sua transação.**
O Postgres solta os bloqueios no fim da transação. Com uma só para as três tentativas, um pedido seguraria o veículo recusado enquanto espera o seguinte, e dois pedidos com preferências invertidas travariam um ao outro. Essa versão foi testada em uma cópia do projeto, e o Postgres acusou o deadlock.
Assim continua valendo a regra da reserva: uma carga e um veículo por vez, nesta ordem.

**A carga é relida a cada tentativa.**
Entre duas tentativas, outro pedido pode mexer nela. O EF devolveria a cópia que já tem em memória, e a alocação sairia com um número já usado, que Cargas ignoraria. Por isso toda transação começa esquecendo o que foi lido antes.

**Passa ao seguinte sempre que o veículo não serve mais.**
O enunciado fala em perder a disputa, mas o veículo também pode ter sido inativado depois da recomendação. Quem chamou não escolheu aquele veículo, então não faz sentido devolver a ele um erro sobre isso.

**Uma carga já alocada devolve 200 com a alocação existente.**
Vale mesmo que tenha sido alocada à mão. O pedido é "arrume um veículo para esta carga", e ela já tem um. Nesse caso a resposta vem sem a nota, que não fica guardada.

**Sem nenhum veículo disponível, a resposta é 409.**
Vale para quem perdeu as três tentativas e para quem não encontrou candidato algum. Para quem chama é a mesma situação: agora não há espaço, e daqui a pouco pode haver.

**As features não se chamam, e a sequência da reserva aparece duas vezes.**
Bloquear, reservar e publicar são os mesmos passos em `AlocarCarga` e em `AlocarAutomaticamente`. As regras estão no domínio, e as duas as usam. O que se repete é a coordenação, que já é diferente: uma recusa o pedido, a outra passa ao próximo veículo.

**O teste disputa três veículos ao mesmo tempo.**
São 50 cargas para 30 vagas, metade com a preferência invertida. Entram exatamente 30.

**O limite são as três tentativas.**
Se muitos operadores pedirem ao mesmo tempo cargas da mesma região, todos recebem os mesmos três veículos, e alguém pode ouvir 409 com um quarto ainda livre. Repetir o pedido resolve, porque a recomendação nova já não traz os cheios.

## Leituras

**As listagens usam Dapper, e o resto usa EF.**
Quem grava passa pelo modelo, e o EF cuida de rastrear a mudança, da concorrência e do outbox. Uma listagem não tem regra a proteger: só copia colunas para a resposta.

**O total e a página vão ao banco em uma só ida.**
São dois `SELECT` no mesmo comando. O EF faz uma ida para cada um. Tempo mediano para listar 20 veículos, em 600 chamadas de cada versão:

| | EF, duas idas | Dapper, duas idas | Dapper, uma ida |
|---|---|---|---|
| Banco ao lado da API | 2,5 ms | 2,2 ms | 2,0 ms |
| Banco a quase 3 ms de distância | 7,9 ms | 7,5 ms | 4,6 ms |

A coluna do meio não existe no projeto: serviu para saber de onde vem o ganho. Com o banco ao lado, a troca economiza meio milissegundo, que ninguém percebe. O que pesa é a ida a menos, e só quando há rede no caminho. Listar cargas deu resultado parecido.

**O preço é que o compilador não confere o SQL.**
Uma coluna renomeada só falha ao rodar. Por isso os testes comparam cada campo da listagem com o da consulta por id, que continua no EF. Eles foram escritos antes da troca e passaram, sem alteração, nas duas versões.

**A recomendação continua no EF.**
Os filtros dela são expressões em C#, usadas também na reserva. Em SQL escrito à mão, a regra existiria duas vezes.

**No começo, o Dapper ficou de fora.**
O EF com projeção já lia só o necessário, e isso continua verdade. Mudei de ideia nas listagens pela separação entre gravar e listar e pela ida a menos.

## Idempotência ao publicar

**A chave e um resumo do conteúdo ficam na própria carga.**
São gravados no mesmo `INSERT`, então nunca existe chave sem carga. O resumo (SHA-256) é o que distingue a repetição legítima da chave reaproveitada para outra carga, que devolve 409.
Ele considera a forma como os valores foram escritos: `12000` e `12000.0` são pedidos diferentes. Quem repete por falha de rede reenvia o mesmo conteúdo.

**Quem impede a duplicata é o índice único, por embarcador.**
Duas chamadas simultâneas passam pela consulta prévia sem se ver. A que perde no banco lê e devolve a carga da outra.

**A repetição é reconhecida antes das regras.**
Repetir a chamada depois que a janela de coleta começou devolve a carga já publicada, e não um erro de janela no passado.

## API

**As rotas não têm prefixo de versão.**
O contrato pede `/cargas`, não `/v1/cargas`. A versão vem no cabeçalho `X-Api-Version` ou em `?api-version=`, e a 1 vale quando nada é informado.

**A diferença entre 400 e 422 é o que se precisa saber para decidir.**
Se basta olhar o payload, é 400. Se depende do estado ou do relógio, é 422.

Na janela de coleta, fim antes do início é 400, e início no passado é 422.

**Data sem fuso vale como UTC.**
O .NET usaria o fuso do servidor, e o mesmo payload teria horários diferentes na máquina do desenvolvedor e no contêiner.

**Origem igual ao destino é comparada pela coordenada.**
Um frete dentro da mesma cidade é legítimo, e dois nomes para o mesmo ponto não são dois lugares.

**Alocar uma carga já cancelada ou entregue devolve 422.**
É uma regra sobre o estado da carga, não uma disputa. Cancelar uma alocação encerrada pela entrega também é 422.

**Entregar logo após alocar pode devolver 422.**
A carga só passa a Alocada quando o evento da Alocação é processado. É o custo da consistência eventual, e basta repetir a chamada.

**Entregar no meio de uma realocação pode guardar a alocação anterior.**
Se o operador troca o veículo e o embarcador entrega antes de o aviso chegar, a carga fica com o `alocacaoId` que conhecia. A capacidade é liberada corretamente, porque a Alocação usa a alocação ativa dela, e não a que a carga informa.

**Entregar enquanto o operador cancela a alocação pode valer para os dois.**
A carga termina Entregue, e a alocação, Cancelada. Cada contexto decide com o que sabe naquele instante. A capacidade é devolvida uma única vez. Para impedir, a entrega teria de consultar a Alocação antes, e os dois contextos deixariam de ser independentes.

**Um único lugar associa erro a status HTTP.**
O domínio e os handlers lançam erros com significado de negócio (`ConflitoException`, `RegraDeNegocioException`, `RecursoNaoEncontradoException`). O tratador global os traduz para Problem Details.
Os erros que o ASP.NET gera sozinho também saem em português e sem nomes internos. Para os de leitura, o framework só oferece um texto em inglês, que é interpretado. Se ele mudar em uma versão futura, a resposta fica genérica e os testes acusam.

**A validação de entrada é um filtro aplicado a todas as rotas.**
Ela roda antes do handler. Uma feature nova só declara o seu validador.
O filtro ignora entrada sem validador, então um teste percorre todas as rotas e falha se alguma receber dados sem ter um.

**Placa repetida devolve 422.**
O enunciado a trata como regra de negócio e não a lista entre os casos de 409. Quem garante a unicidade é o índice do banco: consultar antes de gravar não impediria dois cadastros simultâneos.

**Veículo inativo não pode ser alterado, e não há reativação.**
O enunciado não prevê reativar. Aceitar alteração sugeriria que o veículo voltou a operar.

## Segurança

**Recurso de outro dono devolve 404, não 403.**
Um 403 confirmaria que o recurso existe.

**Os usuários e a chave do JWT ficam só na configuração de desenvolvimento.**
Fora dela a aplicação não sobe sem uma chave, e a lista de usuários fica vazia.

## Dados de demonstração

**O seed chega à Alocação pelos eventos, como qualquer outro dado.**
Gravar direto nas cópias locais seria mais rápido, mas criaria um segundo caminho, que os contextos não têm em produção. O custo é cerca de meio minuto na primeira subida.

**É sempre o mesmo.**
Os ids são sequenciais e o sorteio tem semente fixa, então o roteiro do README dá o mesmo resultado em qualquer máquina. Só é carregado em desenvolvimento.

## O que ficou de fora

- **Três dos seis itens opcionais.** Fiz o teste de carga, que é mais uma prova da disputa, a alocação automática, o que mais ajuda o operador, e o Dapper nas listagens. Os outros:
  - **Carga em texto livre:** por prazo e prioridade. Além disso, traria um provedor externo, com chave, custo e falhas próprias, para uma comodidade distante do desafio central.
  - **BDD:** também por prazo e prioridade. Os testes já têm nomes que são frases do negócio, e outra ferramenta seria mais uma camada para manter.
  - **Behaviors de pipeline:** a validação já acontece antes do handler, e a transação fica à vista em cada um, porque a ordem dos bloqueios faz parte da regra.
- **Cadastro de usuários.** São fixos, como o enunciado permite. Não há renovação nem revogação de token.
- **Reenvio de eventos esgotados.** Um evento que falha dez vezes fica no outbox com o erro. Reenviar exige zerar as tentativas direto no banco.
- **Limpeza do outbox.** Os eventos entregues ficam na tabela. O índice só cobre os pendentes, então a leitura não piora, mas o espaço cresce.
- **Datas na capacidade.** Uma alocação ativa ocupa o veículo sem considerar a janela de coleta. É uma simplificação do enunciado.

## O que eu faria com mais tempo

Nesta ordem:

1. **Métricas e alertas:** idade do evento pendente mais antigo, eventos esgotados e tempo de espera pelo bloqueio. São os primeiros sinais de problema neste desenho.
2. **Consumo de eventos em lotes,** para que uma carga grande, como a do seed, chegue em poucos segundos.
3. **Limite de alocações simultâneas,** menor que o número de conexões. A disputa por um veículo deixaria de atrasar o resto da API, e o excesso receberia 503 em vez de 500.
4. **Rotina de limpeza e tela de reenvio** do outbox.

## Onde usei IA

Usei o Claude Code, da Anthropic, em todo o projeto. Ele escreveu o código, os testes e a documentação, a partir do enunciado e das minhas orientações.

- **Planejamento:** a arquitetura, a estratégia de concorrência e a ordem das etapas foram propostas por ele em um plano, que aprovei antes de haver código.
- **Execução:** o trabalho foi dividido em sete etapas, com uma parada para minha revisão ao fim de cada uma. Depois vieram três opcionais: o teste de carga, a alocação automática e o Dapper nas listagens. As respostas da alocação automática foram propostas por ele e aprovadas por mim antes do código.
- **Decisões minhas:** manter as alocações de um veículo inativado, responder 422 para placa repetida, não permitir alterar nem reativar um veículo inativo, ter um tipo por arquivo, criar o teste que acusa rota sem validador e fazer, entre os opcionais, o teste de carga, a alocação automática e o Dapper nas listagens. Este último partiu do que costumo usar: EF onde o modelo importa e Dapper em listas. Ele mediu antes e avisou que o ganho seria pequeno, e mantive a escolha.
- **Conferência:** além dos testes, a solução foi posta à prova no Docker, com duas instâncias, quedas provocadas e bloqueios retirados de propósito para ver os testes falharem. Ao fim das sete etapas, um segundo agente de IA revisou o repositório contra o enunciado, e o que apontou foi corrigido ou registrado neste documento.
