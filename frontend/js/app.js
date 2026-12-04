if (!Sessao.token()) window.location.href = "index.html";

const ROTULO_STATUS = { Pendente: "Pendente", EmAndamento: "Em andamento", Concluida: "Concluída", Cancelada: "Cancelada" };
const ROTULO_PRIORIDADE = { Baixa: "Baixa", Media: "Média", Alta: "Alta", Urgente: "Urgente" };
const COR_PRIORIDADE = { Baixa: "secondary", Media: "info", Alta: "warning", Urgente: "danger" };

let categorias = [];

function esc(valor) {
  const d = document.createElement("div");
  d.textContent = valor ?? "";
  return d.innerHTML;
}

function formatarData(iso) {
  if (!iso) return "-";
  const d = new Date(iso.endsWith("Z") ? iso : iso + "Z");
  return d.toLocaleString("pt-BR", { dateStyle: "short", timeStyle: "short" });
}

function paraInputLocal(iso) {
  if (!iso) return "";
  const d = new Date(iso.endsWith("Z") ? iso : iso + "Z");
  const pad = (n) => String(n).padStart(2, "0");
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
}

function deInputLocal(valor) {
  return valor ? new Date(valor).toISOString() : null;
}

function alertar(texto, tipo = "danger", alvo = "alerta") {
  const el = document.getElementById(alvo);
  el.innerHTML = `<div class="alert alert-${tipo} alert-dismissible" role="alert"><span></span>
    <button type="button" class="btn-close" data-bs-dismiss="alert"></button></div>`;
  el.querySelector("span").textContent = texto;
  if (alvo === "alerta") window.scrollTo({ top: 0, behavior: "smooth" });
}

function preencherSelect(select, opcoes, rotuloVazio) {
  select.innerHTML = (rotuloVazio !== undefined ? `<option value="">${rotuloVazio}</option>` : "") +
    opcoes.map(([valor, texto]) => `<option value="${esc(String(valor))}">${esc(texto)}</option>`).join("");
}

document.getElementById("nome-usuario").textContent = Sessao.usuario()?.nome ?? "";
document.getElementById("btn-sair").addEventListener("click", () => { Sessao.limpar(); window.location.href = "index.html"; });

function mostrarSecao(nome) {
  for (const s of ["dashboard", "tarefas", "categorias"])
    document.getElementById("secao-" + s).classList.toggle("d-none", s !== nome);
  document.querySelectorAll("[data-secao]").forEach(a => a.classList.toggle("active", a.dataset.secao === nome));
  document.getElementById("alerta").innerHTML = "";

  if (nome === "dashboard") carregarDashboard();
  if (nome === "tarefas") carregarTarefas();
  if (nome === "categorias") carregarCategorias();
}
document.querySelectorAll("[data-secao]").forEach(a =>
  a.addEventListener("click", (e) => { e.preventDefault(); mostrarSecao(a.dataset.secao); }));

async function carregarDashboard() {
  try {
    const [r, atrasadas, proximas] = await Promise.all([
      Api.get("/tarefas/resumo"),
      Api.get("/tarefas/atrasadas"),
      Api.get("/tarefas/vencimento-proximo")
    ]);

    const cartoes = [
      ["total", "Total de tarefas", r.total],
      ["pendente", "Pendentes", r.pendentes],
      ["andamento", "Em andamento", r.emAndamento],
      ["concluida", "Concluídas", r.concluidas],
      ["atrasada", "Atrasadas", r.atrasadas]
    ];
    document.getElementById("cartoes-resumo").innerHTML = cartoes.map(([cls, titulo, n]) => `
      <div class="col-6 col-md"><div class="card cartao-resumo ${cls} shadow-sm"><div class="card-body">
        <div class="text-muted small">${titulo}</div><div class="numero">${n}</div></div></div></div>`).join("");

    const item = (t) => `<li class="list-group-item d-flex justify-content-between">
        <span>${esc(t.titulo)}</span><small class="text-muted">${formatarData(t.dataVencimento)}</small></li>`;
    document.getElementById("lista-atrasadas").innerHTML =
      atrasadas.map(item).join("") || `<li class="list-group-item text-muted">Nenhuma tarefa atrasada.</li>`;
    document.getElementById("lista-proximas").innerHTML =
      proximas.map(item).join("") || `<li class="list-group-item text-muted">Nenhuma tarefa próxima do vencimento.</li>`;
  } catch (e) { alertar(e.message); }
}

function montarQuery() {
  const p = new URLSearchParams();
  const titulo = document.getElementById("f-titulo").value.trim();
  if (titulo) p.set("titulo", titulo);
  for (const [campo, id] of [["status", "f-status"], ["prioridade", "f-prioridade"], ["categoriaId", "f-categoria"]]) {
    const v = document.getElementById(id).value;
    if (v) p.set(campo, v);
  }
  return p.toString();
}

async function carregarTarefas() {
  try {
    if (!categorias.length) await carregarCategorias(true);

    const atalho = document.getElementById("f-atalho").value;
    const rota = atalho ? "/tarefas/" + atalho : "/tarefas";
    const q = montarQuery();
    const tarefas = await Api.get(rota + (q ? "?" + q : ""));

    const corpo = document.getElementById("tabela-tarefas");
    if (!tarefas.length) {
      corpo.innerHTML = `<tr><td colspan="6" class="text-center text-muted py-4">Nenhuma tarefa encontrada.</td></tr>`;
      return;
    }

    corpo.innerHTML = tarefas.map(t => `
      <tr class="${t.atrasada ? "linha-atrasada" : ""}">
        <td><a href="#" class="fw-semibold text-decoration-none" data-acao="ver" data-id="${t.id}">${esc(t.titulo)}</a>
            ${t.atrasada ? '<span class="badge text-bg-danger ms-1">Atrasada</span>' : ""}</td>
        <td><span class="bolinha-cor" style="background:${esc(t.categoriaCor)}"></span>${esc(t.categoriaNome)}</td>
        <td>
          <select class="form-select form-select-sm select-compacto" data-acao="prioridade" data-id="${t.id}">
            ${Object.entries(ROTULO_PRIORIDADE).map(([v, r]) => `<option value="${v}" ${t.prioridade === v ? "selected" : ""}>${r}</option>`).join("")}
          </select>
        </td>
        <td>
          <select class="form-select form-select-sm select-compacto" data-acao="status" data-id="${t.id}" data-atual="${t.status}">
            ${Object.entries(ROTULO_STATUS).map(([v, r]) => `<option value="${v}" ${t.status === v ? "selected" : ""}>${r}</option>`).join("")}
          </select>
        </td>
        <td>${formatarData(t.dataVencimento)}</td>
        <td class="text-end text-nowrap">
          <button class="btn btn-sm btn-outline-secondary" data-acao="editar" data-id="${t.id}">Editar</button>
          <button class="btn btn-sm btn-outline-danger" data-acao="excluir" data-id="${t.id}">Excluir</button>
        </td>
      </tr>`).join("");
  } catch (e) { alertar(e.message); }
}

const tabelaTarefas = document.getElementById("tabela-tarefas");

tabelaTarefas.addEventListener("click", async (ev) => {
  const el = ev.target.closest("[data-acao]");
  if (!el || el.tagName === "SELECT") return;
  ev.preventDefault();
  const id = el.dataset.id;
  try {
    if (el.dataset.acao === "ver") await abrirDetalhe(id);
    if (el.dataset.acao === "editar") await abrirFormTarefa(id);
    if (el.dataset.acao === "excluir" && confirm("Excluir esta tarefa? Esta ação não pode ser desfeita.")) {
      await Api.delete("/tarefas/" + id);
      alertar("Tarefa excluída.", "success");
      carregarTarefas();
    }
  } catch (e) { alertar(e.message); }
});

tabelaTarefas.addEventListener("change", async (ev) => {
  const el = ev.target;
  if (el.tagName !== "SELECT") return;
  try {
    if (el.dataset.acao === "status")
      await Api.patch(`/tarefas/${el.dataset.id}/status`, { status: el.value });
    if (el.dataset.acao === "prioridade")
      await Api.patch(`/tarefas/${el.dataset.id}/prioridade`, { prioridade: el.value });
    alertar("Tarefa atualizada.", "success");
  } catch (e) {
    alertar(e.message);
  }
  carregarTarefas();
});

async function abrirDetalhe(id) {
  const t = await Api.get("/tarefas/" + id);
  document.getElementById("corpo-detalhe").innerHTML = `
    <h5>${esc(t.titulo)} ${t.atrasada ? '<span class="badge text-bg-danger">Atrasada</span>' : ""}</h5>
    <p class="text-muted">${esc(t.descricao) || "<em>Sem descrição</em>"}</p>
    <dl class="row mb-0">
      <dt class="col-5">Categoria</dt><dd class="col-7">${esc(t.categoriaNome)}</dd>
      <dt class="col-5">Prioridade</dt><dd class="col-7"><span class="badge text-bg-${COR_PRIORIDADE[t.prioridade]}">${ROTULO_PRIORIDADE[t.prioridade]}</span></dd>
      <dt class="col-5">Status</dt><dd class="col-7">${ROTULO_STATUS[t.status]}</dd>
      <dt class="col-5">Início</dt><dd class="col-7">${formatarData(t.dataInicio)}</dd>
      <dt class="col-5">Vencimento</dt><dd class="col-7">${formatarData(t.dataVencimento)}</dd>
      <dt class="col-5">Conclusão</dt><dd class="col-7">${formatarData(t.dataConclusao)}</dd>
      <dt class="col-5">Criada em</dt><dd class="col-7">${formatarData(t.dataCriacao)}</dd>
      <dt class="col-5">Atualizada em</dt><dd class="col-7">${formatarData(t.dataAtualizacao)}</dd>
    </dl>`;
  bootstrap.Modal.getOrCreateInstance("#modal-detalhe").show();
}

async function abrirFormTarefa(id) {
  document.getElementById("alerta-modal-tarefa").innerHTML = "";
  document.getElementById("form-tarefa").reset();
  document.getElementById("t-id").value = id || "";

  const ativas = categorias.filter(c => c.ativo);
  preencherSelect(document.getElementById("t-categoria"), ativas.map(c => [c.id, c.nome]), "Selecione...");
  preencherSelect(document.getElementById("t-prioridade"), Object.entries(ROTULO_PRIORIDADE));
  preencherSelect(document.getElementById("t-status"), Object.entries(ROTULO_STATUS));
  document.getElementById("t-prioridade").value = "Media";

  document.getElementById("grupo-status").classList.toggle("d-none", !id);
  document.getElementById("titulo-modal-tarefa").textContent = id ? "Editar tarefa" : "Nova tarefa";

  if (id) {
    const t = await Api.get("/tarefas/" + id);
    if (!ativas.some(c => c.id === t.categoriaId))
      document.getElementById("t-categoria").insertAdjacentHTML("beforeend",
        `<option value="${t.categoriaId}">${esc(t.categoriaNome)} (inativa)</option>`);
    document.getElementById("t-titulo").value = t.titulo;
    document.getElementById("t-descricao").value = t.descricao ?? "";
    document.getElementById("t-categoria").value = t.categoriaId;
    document.getElementById("t-prioridade").value = t.prioridade;
    document.getElementById("t-status").value = t.status;
    document.getElementById("t-inicio").value = paraInputLocal(t.dataInicio);
    document.getElementById("t-vencimento").value = paraInputLocal(t.dataVencimento);
  }
  bootstrap.Modal.getOrCreateInstance("#modal-tarefa").show();
}

document.getElementById("btn-nova-tarefa").addEventListener("click", () => abrirFormTarefa().catch(e => alertar(e.message)));

document.getElementById("form-tarefa").addEventListener("submit", async (ev) => {
  ev.preventDefault();
  const id = document.getElementById("t-id").value;
  const corpo = {
    titulo: document.getElementById("t-titulo").value,
    descricao: document.getElementById("t-descricao").value || null,
    prioridade: document.getElementById("t-prioridade").value,
    dataInicio: deInputLocal(document.getElementById("t-inicio").value),
    dataVencimento: deInputLocal(document.getElementById("t-vencimento").value),
    categoriaId: Number(document.getElementById("t-categoria").value) || null
  };
  try {
    if (id) {
      corpo.status = document.getElementById("t-status").value;
      await Api.put("/tarefas/" + id, corpo);
    } else {
      await Api.post("/tarefas", corpo);
    }
    bootstrap.Modal.getInstance("#modal-tarefa").hide();
    alertar(id ? "Tarefa atualizada." : "Tarefa criada.", "success");
    carregarTarefas();
  } catch (e) { alertar(e.message, "danger", "alerta-modal-tarefa"); }
});

document.getElementById("form-filtros").addEventListener("submit", (ev) => { ev.preventDefault(); carregarTarefas(); });
document.getElementById("btn-limpar-filtros").addEventListener("click", () => {
  document.getElementById("form-filtros").reset();
  carregarTarefas();
});

async function carregarCategorias(silencioso = false) {
  try {
    categorias = await Api.get("/categorias");
    preencherSelect(document.getElementById("f-categoria"), categorias.map(c => [c.id, c.nome]), "Categoria (todas)");
    preencherSelect(document.getElementById("f-status"), Object.entries(ROTULO_STATUS), "Status (todos)");
    preencherSelect(document.getElementById("f-prioridade"), Object.entries(ROTULO_PRIORIDADE), "Prioridade (todas)");
    if (silencioso) return;

    document.getElementById("tabela-categorias").innerHTML = categorias.map(c => `
      <tr>
        <td><span class="bolinha-cor" style="background:${esc(c.cor)}"></span>${esc(c.nome)}</td>
        <td><code>${esc(c.codigo)}</code></td>
        <td>${esc(c.descricao) || "-"}</td>
        <td><span class="badge text-bg-${c.ativo ? "success" : "secondary"}">${c.ativo ? "Ativa" : "Inativa"}</span></td>
        <td class="text-end text-nowrap">
          <button class="btn btn-sm btn-outline-secondary" data-acao="editar" data-id="${c.id}">Editar</button>
          <button class="btn btn-sm btn-outline-warning" data-acao="ativar" data-id="${c.id}" data-ativo="${c.ativo}">${c.ativo ? "Desativar" : "Ativar"}</button>
          <button class="btn btn-sm btn-outline-danger" data-acao="excluir" data-id="${c.id}">Excluir</button>
        </td>
      </tr>`).join("") || `<tr><td colspan="5" class="text-center text-muted py-4">Nenhuma categoria cadastrada.</td></tr>`;
  } catch (e) { alertar(e.message); }
}

document.getElementById("tabela-categorias").addEventListener("click", async (ev) => {
  const el = ev.target.closest("[data-acao]");
  if (!el) return;
  const id = el.dataset.id;
  try {
    if (el.dataset.acao === "editar") abrirFormCategoria(categorias.find(c => c.id == id));
    if (el.dataset.acao === "ativar") {
      await Api.patch(`/categorias/${id}/ativar`, { ativo: el.dataset.ativo !== "true" });
      carregarCategorias();
    }
    if (el.dataset.acao === "excluir" && confirm("Excluir esta categoria?")) {
      await Api.delete("/categorias/" + id);
      alertar("Categoria excluída.", "success");
      carregarCategorias();
    }
  } catch (e) { alertar(e.message); }
});

function abrirFormCategoria(c) {
  document.getElementById("alerta-modal-categoria").innerHTML = "";
  document.getElementById("form-categoria").reset();
  document.getElementById("titulo-modal-categoria").textContent = c ? "Editar categoria" : "Nova categoria";
  document.getElementById("c-id").value = c?.id ?? "";
  document.getElementById("c-nome").value = c?.nome ?? "";
  document.getElementById("c-codigo").value = c?.codigo ?? "";
  document.getElementById("c-descricao").value = c?.descricao ?? "";
  document.getElementById("c-cor").value = c?.cor ?? "#0d6efd";
  bootstrap.Modal.getOrCreateInstance("#modal-categoria").show();
}
document.getElementById("btn-nova-categoria").addEventListener("click", () => abrirFormCategoria());

document.getElementById("form-categoria").addEventListener("submit", async (ev) => {
  ev.preventDefault();
  const id = document.getElementById("c-id").value;
  const corpo = {
    nome: document.getElementById("c-nome").value,
    codigo: document.getElementById("c-codigo").value,
    descricao: document.getElementById("c-descricao").value || null,
    cor: document.getElementById("c-cor").value
  };
  try {
    if (id) await Api.put("/categorias/" + id, corpo);
    else await Api.post("/categorias", corpo);
    bootstrap.Modal.getInstance("#modal-categoria").hide();
    alertar(id ? "Categoria atualizada." : "Categoria criada.", "success");
    carregarCategorias();
  } catch (e) { alertar(e.message, "danger", "alerta-modal-categoria"); }
});

carregarCategorias(true).then(() => mostrarSecao("dashboard"));
