# Decisões

Registro das escolhas do projeto e dos motivos, escrito à medida que a solução avança.

## Fronteiras

**`Contracts` é o único projeto que os contextos têm em comum.**
Ele guarda os eventos de integração e, na pasta `Comum`, o pouco que todos precisam falar igual: os três erros de aplicação, os papéis e as políticas.
A alternativa seria repetir esse código em cada contexto. Preferi um vocabulário só, mantido pequeno e sem regra de negócio.

**Os tipos de veículo ficam nos contratos.**
Baú, sider, graneleiro e refrigerado são vocabulário publicado: aparecem nos eventos e valem igual na Frota e na Alocação. Um enum por contexto só criaria conversões entre cópias idênticas.

## Estilo de domínio

**Frota é anêmica.**
Ela guarda e divulga dados, e suas regras cabem na validação de entrada e em um índice único. Um agregado rico aqui seria cerimônia. Os handlers usam o `DbContext` direto, sem repositório.

## Eventos

**O outbox fica no schema de cada contexto.**
O evento é gravado na mesma transação da mudança que o originou: ou os dois existem, ou nenhum.

**O evento leva o retrato completo do veículo e uma versão crescente.**
Quem consome não precisa ter visto os eventos anteriores. Basta aplicar o retrato de maior versão, então duplicados e atrasados deixam de ser problema.
A mesma versão protege a Frota: de duas alterações simultâneas, a que perde recebe 409 em vez de apagar a outra em silêncio.

## API

**As rotas não têm prefixo de versão.**
O contrato pede `/cargas`, não `/v1/cargas`. A versão vem no cabeçalho `X-Api-Version` ou em `?api-version=`, e a 1 vale quando nada é informado.

**A diferença entre 400 e 422 é o que se precisa saber para decidir.**
Se basta olhar o payload, é 400. Se depende do estado ou do relógio, é 422.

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
