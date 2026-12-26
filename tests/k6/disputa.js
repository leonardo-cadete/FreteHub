// Muitos operadores disputam o mesmo veículo. Reprova se couber uma carga a mais, ou a menos, do que o veículo suporta.
// Uso: docker compose run --rm k6
import http from 'k6/http';
import exec from 'k6/execution';
import { fail, sleep } from 'k6';
import { Counter } from 'k6/metrics';

const API = __ENV.API || 'http://localhost:8080';
const OPERADORES = Number(__ENV.OPERADORES || 200);
const CARGAS = Number(__ENV.CARGAS || Math.max(1000, OPERADORES));

const PESO_DA_CARGA_KG = 100;
const CAPACIDADE_KG = 10000;
const CABEM = Math.min(CARGAS, CAPACIDADE_KG / PESO_DA_CARGA_KG);

const alocadas = new Counter('alocadas');
const recusadas = new Counter('recusadas');

// Perder a disputa (409) e esperar um evento chegar (404) fazem parte do teste. Não contam como falha em http_req_failed.
http.setResponseCallback(http.expectedStatuses({ min: 200, max: 299 }, 404, 409));

export const options = {
  setupTimeout: '3m',
  batch: 50,
  batchPerHost: 50,
  scenarios: {
    disputa: { executor: 'shared-iterations', exec: 'disputar', vus: OPERADORES, iterations: CARGAS },
    // Quem não participa da disputa. Consulta em ritmo fixo, 50 vezes por segundo, para mostrar se ela atrasa o resto da API.
    vizinho: { executor: 'constant-arrival-rate', exec: 'consultarVizinho', rate: 50, duration: '5s', preAllocatedVUs: 200 },
  },
  thresholds: {
    // As duas contas exatas somam todas as cargas: qualquer outra resposta reprova.
    alocadas: [`count==${CABEM}`],
    recusadas: [`count==${CARGAS - CABEM}`],
    // 15 s é quanto a API espera por uma conexão livre com o banco antes de falhar.
    'http_req_duration{scenario:disputa}': ['p(95)<15000'],
    'http_req_duration{scenario:vizinho}': ['p(95)<15000'],
  },
};

export function setup() {
  esperar('a API', () => http.get(`${API}/health`).status === 200);

  const transportadora = entrar('transportadora1');
  const embarcador = entrar('embarcador1');
  const operador = entrar('operador');

  const cargas = publicarCargas(embarcador, CARGAS);
  const veiculo = cadastrarVeiculo(transportadora);

  // Criados por último: como os eventos saem em ordem, quando estes chegam à Alocação os outros já chegaram.
  const veiculoVizinho = cadastrarVeiculo(transportadora);
  const [cargaVizinha] = publicarCargas(embarcador, 1);
  let resposta;
  esperar('os eventos', () => (resposta = alocar(operador, cargaVizinha, veiculoVizinho)).status !== 404);

  return { transportadora, operador, cargas, veiculo, veiculoVizinho, alocacaoVizinha: exigir(resposta, 201).json('id') };
}

export function disputar({ operador, cargas, veiculo }) {
  const { status } = alocar(operador, cargas[exec.scenario.iterationInTest], veiculo);

  if (status === 201) alocadas.add(1);
  if (status === 409) recusadas.add(1);
}

export function consultarVizinho({ operador, alocacaoVizinha }) {
  // Depois que a disputa acaba, as consultas voltariam a ser rápidas e esconderiam o atraso.
  if (exec.instance.vusActive > OPERADORES) http.get(`${API}/alocacoes/${alocacaoVizinha}`, operador);
}

// Inativos, os veículos do teste não aparecem nas recomendações.
export function teardown({ transportadora, veiculo, veiculoVizinho }) {
  for (const id of [veiculo, veiculoVizinho]) {
    exigir(http.post(`${API}/frota/veiculos/${id}/inativar`, null, transportadora), 204);
  }
}

function entrar(login) {
  const token = exigir(enviar('/auth/token', { login, senha: 'fretehub' }), 200).json('accessToken');

  return { headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${token}` } };
}

function publicarCargas(embarcador, quantas) {
  const amanha = Date.now() + 24 * 60 * 60 * 1000;
  const carga = JSON.stringify({
    origem: { cidade: 'São Paulo', latitude: -23.55, longitude: -46.63 },
    destino: { cidade: 'Santos', latitude: -23.96, longitude: -46.33 },
    pesoKg: PESO_DA_CARGA_KG,
    volumeM3: 0.1,
    tipo: 'Seca',
    janelaDeColeta: { inicio: new Date(amanha), fim: new Date(amanha + 60 * 60 * 1000) },
  });
  const pedidos = Array.from({ length: quantas }, () => [
    'POST',
    `${API}/cargas`,
    carga,
    { headers: { ...embarcador.headers, 'Idempotency-Key': crypto.randomUUID() } },
  ]);

  return http.batch(pedidos).map((resposta) => exigir(resposta, 201).json('id'));
}

function cadastrarVeiculo(transportadora) {
  const veiculo = {
    placa: placaAleatoria(),
    tipo: 'Sider',
    capacidadePesoKg: CAPACIDADE_KG,
    capacidadeVolumeM3: 50,
    latitude: -23.55,
    longitude: -46.63,
  };

  return exigir(enviar('/frota/veiculos', veiculo, transportadora), 201).json('id');
}

function alocar(operador, cargaId, veiculoId) {
  return enviar('/alocacoes', { cargaId, veiculoId }, operador);
}

function enviar(rota, corpo, params = { headers: { 'Content-Type': 'application/json' } }) {
  return http.post(`${API}${rota}`, JSON.stringify(corpo), params);
}

function exigir(resposta, status) {
  if (resposta.status !== status) {
    fail(`${resposta.request.method} ${resposta.url} devolveu ${resposta.status}, e não ${status}: ${resposta.body}`);
  }

  return resposta;
}

function esperar(oQue, chegou) {
  for (let tentativa = 0; tentativa < 240; tentativa++) {
    if (chegou()) return;
    sleep(0.5);
  }

  fail(`${oQue} não ficou pronto em 2 minutos.`);
}

function placaAleatoria() {
  const sortear = (caracteres) => caracteres[Math.floor(Math.random() * caracteres.length)];

  return Array.from('AAA9A99', (posicao) => sortear(posicao === 'A' ? 'ABCDEFGHIJKLMNOPQRSTUVWXYZ' : '0123456789')).join('');
}
