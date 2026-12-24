# Decisões

Registro das escolhas do projeto e dos motivos, escrito à medida que a solução avança.

## Fronteiras

**`Contracts` é o único projeto que os contextos têm em comum.**
Ele guarda os eventos de integração e, na pasta `Comum`, o pouco que todos precisam falar igual: os três erros de aplicação, os papéis e as políticas.
A alternativa seria repetir esse código em cada contexto. Preferi um vocabulário só, mantido pequeno e sem regra de negócio.

**Os tipos de veículo e de carga ficam nos contratos.**
São vocabulário publicado: aparecem nos eventos e valem igual em quem publica e em quem consome. Um enum por contexto só criaria conversões entre cópias idênticas.

## Estilo de domínio

**Frota é anêmica.**
Ela guarda e divulga dados, e suas regras cabem na validação de entrada e em um índice único. Um agregado rico aqui seria cerimônia. Os handlers usam o `DbContext` direto, sem repositório.

**Cargas é rica.**
A carga tem um ciclo de vida, e cada mudança tem regra. O agregado `Carga` é o único que muda o próprio status: não há `set` público, então nenhum handler consegue levar uma carga a um estado proibido.
Peso, volume, coordenada, local e janela são value objects. Um valor inválido nem chega a existir.
Os commands dependem de `IRepositorioDeCargas`, o que permite testá-los com dublê. As consultas projetam direto do `DbContext`, porque não há regra a proteger na leitura.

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

**Cargas usa controle otimista.**
Dois pedidos sobre a mesma carga são raros, então não vale a pena bloquear. O `xmin`, coluna que o Postgres muda a cada gravação, denuncia quem leu um estado que já não vale. O comando HTTP que perde recebe 409.

## Idempotência ao publicar

**A chave e um resumo do conteúdo ficam na própria carga.**
São gravados no mesmo `INSERT`, então nunca existe chave sem carga. O resumo (SHA-256) é o que distingue a repetição legítima da chave reaproveitada para outra carga, que devolve 409.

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

**Entregar logo após alocar pode devolver 422.**
A carga só passa a Alocada quando o evento da Alocação é processado. É o custo da consistência eventual, e basta repetir a chamada.

**Um único lugar associa erro a status HTTP.**
O domínio e os handlers lançam erros com significado de negócio (`ConflitoException`, `RegraDeNegocioException`, `RecursoNaoEncontradoException`). O tratador global os traduz para Problem Details.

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
