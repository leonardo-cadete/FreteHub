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

## Usuários

Todos usam a senha `fretehub` e existem só em desenvolvimento.

| Login | Papel | Representa |
|---|---|---|
| `transportadora1` | transportadora | `a0000000-0000-0000-0000-000000000001` |
| `transportadora2` | transportadora | `a0000000-0000-0000-0000-000000000002` |
| `embarcador1` | embarcador | `e0000000-0000-0000-0000-000000000001` |
| `embarcador2` | embarcador | `e0000000-0000-0000-0000-000000000002` |
| `operador` | operador | (enxerga tudo) |

```bash
curl -X POST http://localhost:8080/auth/token \
  -H "Content-Type: application/json" \
  -d '{"login":"operador","senha":"fretehub"}'
```

No Swagger, cole o `accessToken` em **Authorize**.

## Endpoints

### Frota

| Rota | Quem pode |
|---|---|
| `POST /frota/veiculos` | transportadora |
| `PUT /frota/veiculos/{id}` | transportadora |
| `POST /frota/veiculos/{id}/inativar` | transportadora |
| `GET /frota/veiculos/{id}` | transportadora, operador |
| `GET /frota/veiculos?transportadoraId=&tipo=&status=&pagina=&tamanhoPagina=` | transportadora, operador |

Os valores de `tipo` e `status` diferenciam maiúsculas de minúsculas, como aparecem no Swagger.

## Testar

Requer o SDK do .NET 10 ou superior **e o Docker em execução**: os testes de integração usam um Postgres real, criado com Testcontainers.

```bash
dotnet test
```
