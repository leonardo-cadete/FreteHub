# Decisões

As escolhas do projeto e os motivos. Primeiro, as respostas que o enunciado pede. Depois, as outras decisões que merecem explicação.

## Concorrência

**A reserva bloqueia a carga e depois o veículo, por um instante (`SELECT … FOR UPDATE`).**
Quem chega depois espera, lê a ocupação já atualizada e só então decide. A soma nunca passa do limite, e só recebe 409 quem de fato não coube.

| Alternativa | Por que não |
|---|---|
| Token otimista | Com muitos pedidos no mesmo veículo, quase todos colidem. Ou o cliente recebe 409 com espaço livre, ou a API repete a tentativa várias vezes |
| `UPDATE` atômico com condição | É rápido, mas leva a regra de capacidade para o SQL, fora do domínio |
| Trava em memória | Só funciona com uma instância da API |

**A ordem dos bloqueios é sempre a mesma.**
Alocar, cancelar e os avisos de cancelamento e entrega bloqueiam a carga antes do veículo. Assim, dois pedidos nunca ficam um à espera do outro. Um índice único ainda recusa, no banco, duas alocações ativas para a mesma carga.

**Os testes disputam de verdade.**
50 cargas simultâneas em um veículo onde cabem 10 dão exatamente 10 alocações e 40 respostas 409, tanto no limite de peso quanto no de volume. Sem qualquer um dos dois bloqueios, os testes falham.

**O custo são as conexões com o banco.**
Quem espera pelo veículo segura uma das 50 conexões da instância. No teste de carga com k6 entraram sempre as 100 cargas que cabiam, mas, quando a fila passa das conexões, até quem não disputa nada espera:

| Operadores | Resposta a quem disputa | Resposta a quem só consulta outra coisa |
|---|---|---|
| 40 | 73 ms | 3 ms |
| 200 | 395 ms | 319 ms |
| 3.000 | 4,0 s | 4,2 s |

São medianas, com API, banco e k6 na mesma máquina.

**Cargas usa controle otimista.**
Dois pedidos sobre a mesma carga são raros, então não vale a pena bloquear. Ao cancelar ou entregar, quem perde relê a carga e decide de novo.

## Estilo de domínio

**Frota é anêmica.**
Ela guarda e divulga dados, e suas regras cabem na validação de entrada e em um índice único. Um agregado rico aqui seria cerimônia.

**Cargas é rica.**
A carga tem um ciclo de vida, e cada mudança tem regra. Só o agregado muda o próprio status, então nenhum handler consegue levar a carga a um estado proibido. Peso, volume, coordenada, local e janela são value objects: um valor inválido nem chega a existir.

**Alocação é rica.**
O veículo sabe se uma carga cabe, e a alocação é a única que devolve capacidade. Cancelar a alocação, cancelar a carga e entregar passam pela mesma regra.

## Eventos duplicados e fora de ordem

**Nenhum evento se perde, mas algum pode repetir ou atrasar.**
O evento é gravado em um outbox, na mesma transação da mudança, e entregue em segundo plano. Se a API cair entre entregar e confirmar, ele sai de novo. Se a entrega falhar, é reagendado sem segurar os outros. Por isso os consumidores não contam com entrega única nem com ordem.

**Veículo: vale a maior versão.**
O evento leva o retrato completo do veículo e uma versão crescente. Quem consome ignora versão igual ou menor que a que já tem.

**Carga: o fim pode chegar antes da publicação.**
Os três eventos da carga trazem os mesmos dados. A cópia já nasce encerrada, e a publicação atrasada não a reabre.

**Realocação: cada alocação da mesma carga recebe um número crescente.**
O `alocacaoId` diz qual é a alocação, mas não qual é a mais nova. Com o número, a carga decide:

| Aviso que chega | O que a carga faz |
|---|---|
| Confirmação de número maior que o último conhecido | Passa a Alocada |
| Confirmação de número igual ou menor | Ignora |
| Cancelamento de número menor que o último conhecido | Ignora: é de uma alocação anterior |
| Cancelamento do número atual ou maior | Volta a Publicada e anota o número |
| Qualquer um, com a carga entregue ou cancelada | Ignora |

Um teste aplica os avisos em todas as ordens possíveis, cada um duas vezes, e o estado final é sempre o mesmo.

**O custo é um pequeno atraso, em geral de menos de um segundo.**
Entregar logo após alocar pode devolver 422, até o aviso chegar. Basta repetir.
Se a entrega coincide com uma realocação, a carga pode guardar o `alocacaoId` anterior. Se coincide com o cancelamento da alocação, a carga termina Entregue e a alocação, Cancelada. Nos dois casos a capacidade é devolvida certo, uma única vez.

## Veículo inativado com alocações

**As alocações continuam, e o veículo só deixa de receber novas.**
A carga pode já estar a caminho, e cancelar em silêncio deixaria o embarcador sem transporte por uma mudança de cadastro. Se for preciso, o operador cancela a alocação.
O mesmo vale para reduzir a capacidade abaixo do reservado ou trocar o tipo do veículo: a Frota não conhece as reservas e não teria como recusar.

## O que ficou de fora

- **Três dos seis opcionais.** Carga em texto livre e BDD, por prazo e prioridade. Behaviors de pipeline, porque a validação já acontece antes do handler, e a transação fica à vista em cada um: a ordem dos bloqueios faz parte da regra.
- **Cadastro de usuários.** São fixos, como o enunciado permite, sem renovação nem revogação de token.
- **Limpeza e reenvio do outbox.** Os eventos entregues ficam na tabela. Os que falham dez vezes param, com o último erro guardado, e reenviar exige mexer no banco.

Com mais tempo, eu faria nesta ordem:

1. **Métricas e alertas:** idade do evento pendente mais antigo, eventos esgotados e espera pelo bloqueio.
2. **Consumo de eventos em lotes.** Hoje são cerca de 150 por segundo por instância, e o seed leva meio minuto para chegar à Alocação.
3. **Limite de alocações simultâneas,** menor que o número de conexões. O excesso receberia 503, sem atrasar o resto da API.
4. **Rotina de limpeza e tela de reenvio** do outbox.

## Onde usei IA

Usei o Claude Code, da Anthropic, em todo o projeto. Ele escreveu o código, os testes e a documentação, a partir do enunciado e das minhas orientações.

- **Planejamento:** a arquitetura, a estratégia de concorrência e a ordem das etapas foram propostas por ele em um plano, que aprovei antes de haver código.
- **Execução:** foram sete etapas, com uma parada para minha revisão ao fim de cada uma. Depois vieram três opcionais: o teste de carga, a alocação automática e o Dapper nas listagens. As respostas da alocação automática foram propostas por ele e aprovadas por mim antes do código.
- **Decisões minhas:** manter as alocações de um veículo inativado, responder 422 para placa repetida, não permitir alterar nem reativar um veículo inativo, ter um tipo por arquivo, criar o teste que acusa rota sem validador e escolher os três opcionais. O Dapper partiu do que costumo usar. Ele mediu antes e avisou que o ganho seria pequeno, e mantive a escolha.
- **Conferência:** além dos testes, a solução foi posta à prova no Docker, com duas instâncias, quedas provocadas e bloqueios retirados de propósito para ver os testes falharem. Ao fim das sete etapas, um segundo agente de IA revisou o repositório contra o enunciado, e o que apontou foi corrigido ou registrado neste documento.

## Outras decisões

**`Contracts` é o único projeto em comum.**
Além dos eventos, ele guarda o pouco que todos precisam fazer igual: erros de aplicação, papéis, paginação e a mensagem do outbox. A alternativa era repetir o mesmo código em três lugares. Não há regra de negócio ali.

**Recomendação: o banco elimina, e o C# dá nota.**
Cada filtro é uma expressão escrita uma vez no domínio. O EF a traduz para SQL ao recomendar, e a reserva confere a mesma expressão sobre o veículo bloqueado, então as duas nunca discordam.
O motor não conhece os critérios: um novo é uma classe, uma linha de registro e um peso na configuração. Peso ausente ou inválido impede a API de subir. A resposta leva 23 ms com 5.000 veículos e 153 ms com 100.000.

**Alocação automática: até três veículos, uma transação para cada.**
A escolha é feita sem bloquear nada, e cada tentativa confere o veículo de novo. Com uma transação só, dois pedidos com preferências invertidas travariam um ao outro. Uma carga já alocada devolve 200 com a alocação existente. Sem veículo disponível, a resposta é 409.

**As listagens usam Dapper, e o resto usa EF.**
Uma listagem não tem regra a proteger, só copia colunas. O total e a página vão ao banco em uma ida, e não em duas: com o banco ao lado, a resposta cai de 2,5 para 2,0 ms, e a quase 3 ms de distância, de 7,9 para 4,6 ms. O preço é que o compilador não confere o SQL, e por isso os testes comparam cada campo com o da consulta por id.
A recomendação ficou no EF, porque em SQL escrito à mão os filtros existiriam duas vezes.

**Idempotência: a chave e um resumo do conteúdo ficam na própria carga.**
Quem impede a duplicata é um índice único por embarcador, porque duas chamadas simultâneas passariam por uma consulta prévia. A mesma chave com outro conteúdo devolve 409. O resumo considera a forma escrita: `12000` e `12000.0` são pedidos diferentes.

**400 ou 422 depende do que se precisa saber para decidir.**
Se basta olhar o que foi enviado, é 400. Se depende do estado ou do relógio, é 422. Placa repetida é 422, porque o enunciado a trata como regra de negócio e não a lista entre os casos de 409.

**A versão da API vem no cabeçalho `X-Api-Version` ou em `?api-version=`.**
O contrato pede `/cargas`, não `/v1/cargas`. Sem informar nada, vale a 1.

**Recurso de outro dono devolve 404, não 403.**
Um 403 confirmaria que o recurso existe.
