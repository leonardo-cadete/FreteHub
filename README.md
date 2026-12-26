# FreteHub

O FreteHub conecta embarcadores, que têm carga para transportar, a transportadoras, que têm veículos com capacidade ociosa.
Ele recomenda o melhor veículo para cada carga e reserva capacidade sem nunca passar do limite do veículo.

É um monólito modular em .NET 10. As escolhas de projeto estão em [docs/decisions.md](docs/decisions.md).

## Rodar

Requer apenas Docker.

```bash
docker compose up
```

| O quê | Onde |
|---|---|
| Swagger | http://localhost:8080/swagger |
| Saúde | http://localhost:8080/health |
| Postgres | `localhost:5433`, banco, usuário e senha `fretehub` |
| Logs | no console e em arquivo, em `/app/logs` dentro do contêiner |

A primeira subida aplica as migrations e carrega 5.000 veículos e 10 cargas.
Eles chegam à Alocação pelos eventos, o que leva cerca de meio minuto. Terminou quando a recomendação mostrar `"veiculosAnalisados": 5000`.

Para recomeçar do zero: `docker compose down -v`.

## Experimentar

O roteiro abaixo percorre o fluxo principal e pode ser colado em um terminal Bash. No Windows, use o Git Bash ou faça as mesmas chamadas pelo Swagger.

**1. Entrar como operador**

```bash
API=http://localhost:8080
entrar() {
  curl -s -X POST $API/auth/token -H "Content-Type: application/json" \
    -d "{\"login\":\"$1\",\"senha\":\"fretehub\"}" | sed 's/.*"accessToken":"\([^"]*\)".*/\1/'
}
OPERADOR=$(entrar operador)
```

**2. Pedir os melhores veículos** para 30 toneladas de grãos, de Sorriso a Santos

```bash
CARGA=c0000000-0000-0000-0000-000000000001
curl -s -w "\n" "$API/alocacoes/recomendacoes?cargaId=$CARGA&top=3" -H "Authorization: Bearer $OPERADOR"
```

A primeira sugestão é o veículo de final `1413`, com nota 93,10.

**3. Alocar a carga nele**

```bash
alocar() {
  curl -s -w "\n%{http_code}\n" -X POST $API/alocacoes -H "Authorization: Bearer $OPERADOR" \
    -H "Content-Type: application/json" -d "{\"cargaId\":\"$1\",\"veiculoId\":\"$2\"}"
}
VEICULO=f0000000-0000-0000-0000-000000001413
alocar $CARGA $VEICULO                                  # 201
alocar $CARGA $VEICULO                                  # 200: a mesma alocação
alocar $CARGA f0000000-0000-0000-0000-000000001420      # 409: já está em outro veículo
alocar c0000000-0000-0000-0000-000000000002 $VEICULO    # 409: não cabe mais
```

**4. Ver a carga mudar de estado** com o embarcador dono dela, e entregá-la. As pausas dão tempo de o evento chegar ao outro contexto.

```bash
EMBARCADOR=$(entrar embarcador1)
sleep 1
curl -s -w "\n" $API/cargas/$CARGA -H "Authorization: Bearer $EMBARCADOR"                     # "status":"Alocada"
curl -s -w "\n" -X POST $API/cargas/$CARGA/entregar -H "Authorization: Bearer $EMBARCADOR"    # "status":"Entregue"
sleep 1
alocar c0000000-0000-0000-0000-000000000002 $VEICULO    # 201: a entrega liberou o espaço
```

**5. Deixar a API escolher o veículo** para outra carga

```bash
automatica() {
  curl -s -w "\n%{http_code}\n" -X POST $API/alocacoes/automatica -H "Authorization: Bearer $OPERADOR" \
    -H "Content-Type: application/json" -d "{\"cargaId\":\"$1\"}"
}
automatica c0000000-0000-0000-0000-000000000003    # 201: o veículo de final 4027, com nota 94,77 e o motivo
automatica c0000000-0000-0000-0000-000000000003    # 200: a mesma alocação
```

## Usuários

Todos usam a senha `fretehub` e existem só em desenvolvimento.

| Login | Papel | Representa |
|---|---|---|
| `transportadora1` | transportadora | `a0000000-0000-0000-0000-000000000001` |
| `transportadora2` | transportadora | `a0000000-0000-0000-0000-000000000002` |
| `embarcador1` | embarcador | `e0000000-0000-0000-0000-000000000001` |
| `embarcador2` | embarcador | `e0000000-0000-0000-0000-000000000002` |
| `operador` | operador | (enxerga tudo) |

No Swagger, chame `POST /auth/token` e cole o `accessToken` em **Authorize**.

## Endpoints

### Frota

| Rota | Quem pode |
|---|---|
| `POST /frota/veiculos` | transportadora |
| `PUT /frota/veiculos/{id}` | transportadora |
| `POST /frota/veiculos/{id}/inativar` | transportadora |
| `GET /frota/veiculos/{id}` | transportadora, operador |
| `GET /frota/veiculos?transportadoraId=&tipo=&status=&pagina=&tamanhoPagina=` | transportadora, operador |

### Cargas

| Rota | Quem pode |
|---|---|
| `POST /cargas` | embarcador |
| `POST /cargas/{id}/cancelar` | embarcador |
| `POST /cargas/{id}/entregar` | embarcador |
| `GET /cargas/{id}` | embarcador, operador |
| `GET /cargas?embarcadorId=&status=&de=&ate=&pagina=&tamanhoPagina=` | embarcador, operador |

Publicar exige o cabeçalho `Idempotency-Key`, um texto escolhido por quem chama. Troque o `TOKEN` pelo de um embarcador:

```bash
curl -X POST http://localhost:8080/cargas \
  -H "Authorization: Bearer TOKEN" \
  -H "Idempotency-Key: pedido-001" \
  -H "Content-Type: application/json" \
  -d '{
    "origem": { "cidade": "Sorriso", "latitude": -12.54, "longitude": -55.72 },
    "destino": { "cidade": "Santos", "latitude": -23.96, "longitude": -46.33 },
    "pesoKg": 12000,
    "volumeM3": 40,
    "tipo": "Granel",
    "janelaDeColeta": { "inicio": "2027-06-01T08:00:00Z", "fim": "2027-06-01T18:00:00Z" }
  }'
```

A primeira chamada devolve 201. Repetida, devolve 200 com a mesma carga.

### Alocação

| Rota | Quem pode |
|---|---|
| `GET /alocacoes/recomendacoes?cargaId=&top=5` | operador |
| `POST /alocacoes` | operador |
| `POST /alocacoes/automatica` | operador |
| `POST /alocacoes/{id}/cancelar` | operador |
| `GET /alocacoes/{id}` | operador |

Alocar recebe `{ "cargaId": "...", "veiculoId": "..." }`. Cargas e veículos chegam à Alocação por eventos, em geral em menos de um segundo. Até lá, a resposta é 404.

A alocação automática recebe só `{ "cargaId": "..." }`. Ela tenta o veículo mais recomendado e, se ele deixar de servir nesse meio-tempo, os seguintes, até três. Sem nenhum disponível, a resposta é 409.

A recomendação elimina os veículos que não podem levar a carga e dá nota de 0 a 100 aos demais. `top` vai de 1 a 50 e, se omitido, vale 5. Os pesos ficam em `Recomendacao:Pesos`, no `appsettings.json`, e podem ser trocados sem recompilar. No serviço `api` do `docker-compose.yml`:

```yaml
environment:
  Recomendacao__Pesos__Proximidade: "60"
```

### Convenções

- Datas sem fuso valem como UTC.
- O cabeçalho `X-Correlation-Id` é opcional e volta na resposta. Ele aparece nos logs da requisição e nos da entrega dos eventos que ela gerou.
- `de` e `ate` filtram pela criação da carga e incluem os extremos.
- Nos filtros, `tipo` e `status` diferenciam maiúsculas de minúsculas, como aparecem no Swagger. Um filtro vazio é ignorado.

## Testar

Requer o SDK do .NET 10 **e o Docker em execução**: os testes de integração usam um Postgres real, criado com Testcontainers. Com um SDK mais novo, instale também o runtime do ASP.NET Core 10.

```bash
dotnet test
```

- **Unidade:** regras da carga, value objects, cada critério de nota, o motor com casos fixos e os handlers com dublês.
- **Integração:** a disputa pelo mesmo veículo, o fluxo completo entre os contextos, eventos repetidos e fora de ordem, papéis e erros.

### Teste de carga

Requer apenas Docker. O k6 roda em um contêiner e, se a API não estiver no ar, ela sobe junto.

```bash
docker compose run --rm k6
```

São 200 operadores pedindo o mesmo veículo para 1.000 cargas, e só cabem 100. O teste reprova se passar uma a mais ou uma a menos. Para mudar a disputa:

```bash
docker compose run --rm -e OPERADORES=1000 -e CARGAS=2000 k6
```

Avisos de conexão recusada no começo são o k6 esperando a API subir. Cada execução deixa no banco as cargas que publicou e dois veículos inativos: eles aumentam o `veiculosAnalisados`, mas nunca são recomendados.

Os resultados medidos estão em [docs/decisions.md](docs/decisions.md#concorrência).

## Organização

```
src/
  FreteHub.Api/         host, autenticação, tratamento de erros, despachante do outbox
  FreteHub.Contracts/   eventos de integração e o vocabulário comum
  Modules/
    Frota/              cadastro de veículos
    Cargas/             ciclo de vida da carga
    Alocacao/           recomendação e reserva
tests/
docs/decisions.md
```

Cada módulo tem `Features/`, com uma pasta por caso de uso, `Domain/` e `Infra/`. Nenhum módulo referencia outro, e um teste garante isso.
