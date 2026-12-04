'use strict';

// ====================== Estado e utilitarios ======================
const API = '/api';
const brl = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' });
const dataHora = new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'medium' });

const estado = {
  token: sessionStorage.getItem('token'),
  nome: sessionStorage.getItem('nome'),
  perfil: sessionStorage.getItem('perfil'),
  contas: [],
  contaId: null,
  contaEmEdicao: null
};

const $ = (id) => document.getElementById(id);
const ehAdmin = () => estado.perfil === 'Admin';
const nomeTipo = (t) => (t === 'Poupanca' ? 'Poupança' : t);

function escapar(texto) {
  const d = document.createElement('div');
  d.textContent = String(texto ?? '');
  return d.innerHTML;
}

function mostrarAlerta(mensagem, tipo = 'danger') {
  $('alerta').innerHTML =
    `<div class="alert alert-${tipo} alert-dismissible fade show" role="alert">
       ${escapar(mensagem)}
       <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Fechar"></button>
     </div>`;
}

function limparAlerta() {
  $('alerta').innerHTML = '';
}

// ====================== Chamadas a API (Fetch) ======================
async function extrairErro(resposta) {
  try {
    const corpo = await resposta.json();
    if (corpo.errors) {
      return Object.values(corpo.errors).flat().join(' ');
    }
    return corpo.detail || corpo.title || `Erro ${resposta.status}`;
  } catch {
    return `Erro ${resposta.status}`;
  }
}

async function api(caminho, metodo = 'GET', corpo = null) {
  const headers = { 'Content-Type': 'application/json' };
  if (estado.token) headers['Authorization'] = `Bearer ${estado.token}`;

  let resposta;
  try {
    resposta = await fetch(API + caminho, {
      method: metodo,
      headers,
      body: corpo ? JSON.stringify(corpo) : null
    });
  } catch {
    throw new Error('Não foi possível conectar à API.');
  }

  // fetch so rejeita em erro de rede: por isso conferimos resposta.ok
  if (resposta.status === 401 && estado.token) {
    sair();
    throw new Error('Sessão expirada. Entre novamente.');
  }
  if (!resposta.ok) throw new Error(await extrairErro(resposta));
  if (resposta.status === 204) return null;
  return resposta.json();
}

// ====================== Login / sessao ======================
function salvarSessao(dados) {
  estado.token = dados.token;
  estado.nome = dados.nome;
  estado.perfil = dados.perfil;
  sessionStorage.setItem('token', dados.token);
  sessionStorage.setItem('nome', dados.nome);
  sessionStorage.setItem('perfil', dados.perfil);
}

function sair() {
  sessionStorage.clear();
  estado.token = estado.nome = estado.perfil = null;
  estado.contas = [];
  estado.contaId = null;
  mostrarTela();
}

function mostrarTela() {
  const logado = !!estado.token;
  $('telaLogin').classList.toggle('d-none', logado);
  $('telaPainel').classList.toggle('d-none', !logado);
  $('areaUsuario').classList.toggle('d-none', !logado);
  $('areaUsuario').classList.toggle('d-flex', logado);

  if (!logado) return;

  $('nomeUsuario').textContent = estado.nome;
  $('perfilUsuario').textContent = estado.perfil;

  // Admin so consulta e encerra contas. Operacoes e abertura sao do cliente.
  $('cardOperacao').classList.toggle('d-none', ehAdmin());
  $('formNovaConta').classList.toggle('d-none', ehAdmin());
  $('colExtrato').className = ehAdmin() ? 'col-12' : 'col-lg-7';
  $('tituloContas').textContent = ehAdmin() ? 'Todas as contas' : 'Minhas contas';

  carregarContas();
}

// ====================== Contas (GET, POST, PUT, DELETE) ======================
async function carregarContas() {
  try {
    estado.contas = await api('/contas');
    if (!estado.contas.some((c) => c.id === estado.contaId)) {
      estado.contaId = estado.contas.length ? estado.contas[0].id : null;
    }
    renderizarContas();
    await selecionarConta(estado.contaId);
  } catch (e) {
    mostrarAlerta(e.message);
  }
}

function renderizarContas() {
  const corpo = $('tbContas');
  if (!estado.contas.length) {
    corpo.innerHTML = '<tr><td colspan="5" class="text-center text-muted">Nenhuma conta cadastrada.</td></tr>';
  } else {
    corpo.innerHTML = estado.contas.map((c) => `
      <tr class="${c.id === estado.contaId ? 'linha-selecionada' : ''}">
        <td>${escapar(c.numero)}</td>
        <td>${escapar(nomeTipo(c.tipoConta))}</td>
        <td>${escapar(c.titular)}</td>
        <td class="text-end">${brl.format(c.saldo)}</td>
        <td class="text-end text-nowrap">
          <button class="btn btn-sm btn-outline-secondary" data-acao="extrato" data-id="${c.id}">Extrato</button>
          <button class="btn btn-sm btn-outline-primary" data-acao="editar" data-id="${c.id}">Editar</button>
          <button class="btn btn-sm btn-outline-danger" data-acao="excluir" data-id="${c.id}">Excluir</button>
        </td>
      </tr>`).join('');
  }

  $('selConta').innerHTML = estado.contas
    .map((c) => `<option value="${c.id}">${escapar(c.numero)} (${escapar(nomeTipo(c.tipoConta))})</option>`)
    .join('');
  if (estado.contaId) $('selConta').value = String(estado.contaId);
}

async function selecionarConta(id) {
  estado.contaId = id;
  const conta = estado.contas.find((c) => c.id === id);
  renderizarContas();

  if (!conta) {
    $('saldo').textContent = brl.format(0);
    $('infoConta').textContent = 'Abra uma conta para começar.';
    $('infoTaxa').textContent = '';
    $('tituloExtrato').textContent = '';
    $('tbExtrato').innerHTML = '<tr><td colspan="5" class="text-center text-muted">Sem movimentações.</td></tr>';
    return;
  }

  atualizarSaldoNaTela(conta);
  $('tituloExtrato').textContent = `(conta ${conta.numero})`;
  await carregarExtrato(id);
}

function atualizarSaldoNaTela(conta) {
  $('saldo').textContent = brl.format(conta.saldo);
  $('infoConta').textContent = `Conta ${nomeTipo(conta.tipoConta)} ${conta.numero}`;
  const taxas = {
    Corrente: 'Taxa por saque: R$ 2,50 (fixa).',
    Poupanca: 'Saques sem taxa.',
    Empresarial: 'Taxa por saque: 1,5% do valor.'
  };
  $('infoTaxa').textContent = taxas[conta.tipoConta] ?? '';
}

async function carregarExtrato(id) {
  try {
    const lista = await api(`/contas/${id}/transacoes`);
    $('tbExtrato').innerHTML = lista.length
      ? lista.map((t) => `
        <tr>
          <td>${dataHora.format(new Date(t.dataHora))}</td>
          <td><span class="badge text-bg-${t.tipo === 'Deposito' ? 'success' : 'danger'}">${t.tipo === 'Deposito' ? 'Depósito' : 'Saque'}</span></td>
          <td class="text-end">${brl.format(t.valor)}</td>
          <td class="text-end">${brl.format(t.taxa)}</td>
          <td class="text-end">${brl.format(t.saldoApos)}</td>
        </tr>`).join('')
      : '<tr><td colspan="5" class="text-center text-muted">Sem movimentações.</td></tr>';
  } catch (e) {
    mostrarAlerta(e.message);
  }
}

async function criarConta(evento) {
  evento.preventDefault();
  limparAlerta();
  try {
    const nova = await api('/contas', 'POST', { tipoConta: $('novoTipo').value });
    estado.contaId = nova.id;
    mostrarAlerta(`Conta ${nova.numero} criada com sucesso.`, 'success');
    await carregarContas();
  } catch (e) {
    mostrarAlerta(e.message);
  }
}

function abrirEdicao(id) {
  const conta = estado.contas.find((c) => c.id === id);
  if (!conta) return;
  estado.contaEmEdicao = id;
  $('editNumero').textContent = conta.numero;
  $('editTipo').value = conta.tipoConta;
  bootstrap.Modal.getOrCreateInstance($('modalEditar')).show();
}

async function salvarEdicao() {
  limparAlerta();
  try {
    await api(`/contas/${estado.contaEmEdicao}`, 'PUT', { tipoConta: $('editTipo').value });
    bootstrap.Modal.getOrCreateInstance($('modalEditar')).hide();
    mostrarAlerta('Tipo da conta atualizado.', 'success');
    await carregarContas();
  } catch (e) {
    bootstrap.Modal.getOrCreateInstance($('modalEditar')).hide();
    mostrarAlerta(e.message);
  }
}

async function excluirConta(id) {
  const conta = estado.contas.find((c) => c.id === id);
  if (!conta || !confirm(`Encerrar a conta ${conta.numero}?`)) return;
  limparAlerta();
  try {
    await api(`/contas/${id}`, 'DELETE');
    mostrarAlerta(`Conta ${conta.numero} encerrada.`, 'success');
    await carregarContas();
  } catch (e) {
    mostrarAlerta(e.message);
  }
}

// ====================== Sacar / Depositar ======================
async function operar(tipo) {
  limparAlerta();
  const conta = estado.contas.find((c) => c.id === estado.contaId);
  if (!conta) return mostrarAlerta('Selecione uma conta.', 'warning');

  const valor = parseFloat($('valor').value);
  if (!(valor > 0)) return mostrarAlerta('Informe um valor maior que zero.', 'warning');

  try {
    const transacao = await api(`/contas/${conta.id}/${tipo}`, 'POST', { valor });

    // Atualiza o saldo na tela com o valor calculado pelo servidor
    conta.saldo = transacao.saldoApos;
    atualizarSaldoNaTela(conta);
    renderizarContas();
    await carregarExtrato(conta.id);

    $('valor').value = '';
    const texto = tipo === 'saque'
      ? `Saque de ${brl.format(transacao.valor)} realizado (taxa ${brl.format(transacao.taxa)}).`
      : `Depósito de ${brl.format(transacao.valor)} realizado.`;
    mostrarAlerta(texto, 'success');
  } catch (e) {
    mostrarAlerta(e.message);
  }
}

// ====================== Login e cadastro ======================
async function entrar(evento) {
  evento.preventDefault();
  limparAlerta();
  try {
    const dados = await api('/auth/login', 'POST', {
      email: $('loginEmail').value,
      senha: $('loginSenha').value
    });
    salvarSessao(dados);
    $('formLogin').reset();
    mostrarTela();
  } catch (e) {
    mostrarAlerta(e.message);
  }
}

async function cadastrar(evento) {
  evento.preventDefault();
  limparAlerta();
  try {
    await api('/auth/registrar', 'POST', {
      nome: $('cadNome').value,
      email: $('cadEmail').value,
      senha: $('cadSenha').value
    });
    $('loginEmail').value = $('cadEmail').value;
    $('formCadastro').reset();
    mostrarAlerta('Usuário criado! Agora é só entrar.', 'success');
  } catch (e) {
    mostrarAlerta(e.message);
  }
}

// ====================== Eventos ======================
$('formLogin').addEventListener('submit', entrar);
$('formCadastro').addEventListener('submit', cadastrar);
$('formNovaConta').addEventListener('submit', criarConta);
$('btnSair').addEventListener('click', sair);
$('btnSacar').addEventListener('click', () => operar('saque'));
$('btnDepositar').addEventListener('click', () => operar('deposito'));
$('btnSalvarEdicao').addEventListener('click', salvarEdicao);
$('selConta').addEventListener('change', (e) => selecionarConta(Number(e.target.value)));

$('tbContas').addEventListener('click', (e) => {
  const botao = e.target.closest('button[data-acao]');
  if (!botao) return;
  const id = Number(botao.dataset.id);
  if (botao.dataset.acao === 'extrato') selecionarConta(id);
  if (botao.dataset.acao === 'editar') abrirEdicao(id);
  if (botao.dataset.acao === 'excluir') excluirConta(id);
});

mostrarTela();
