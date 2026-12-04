const Sessao = {
  salvar(token, usuario) {
    localStorage.setItem("token", token);
    localStorage.setItem("usuario", JSON.stringify(usuario));
  },
  token: () => localStorage.getItem("token"),
  usuario: () => JSON.parse(localStorage.getItem("usuario") || "null"),
  limpar() { localStorage.removeItem("token"); localStorage.removeItem("usuario"); }
};

async function chamarApi(metodo, caminho, corpo) {
  const cabecalhos = { "Content-Type": "application/json" };
  const token = Sessao.token();
  if (token) cabecalhos["Authorization"] = "Bearer " + token;

  let resposta;
  try {
    resposta = await fetch(API_URL + caminho, {
      method: metodo,
      headers: cabecalhos,
      body: corpo !== undefined ? JSON.stringify(corpo) : undefined
    });
  } catch (e) {
    throw new Error("Não foi possível conectar à API. Verifique se ela está em execução em " + API_URL);
  }

  if (resposta.status === 401 && !caminho.startsWith("/auth/")) {
    Sessao.limpar();
    window.location.href = "index.html";
    throw new Error("Sessão expirada. Faça login novamente.");
  }

  if (resposta.status === 204) return null;

  let json = null;
  try { json = await resposta.json(); } catch { }

  if (!resposta.ok) {
    let msg = (json && json.mensagem) || "Erro " + resposta.status;
    if (json && json.erros && json.erros.length) msg += ": " + json.erros.join(" | ");
    throw new Error(msg);
  }
  return json ? json.dados : null;
}

const Api = {
  get:    (c)    => chamarApi("GET", c),
  post:   (c, b) => chamarApi("POST", c, b),
  put:    (c, b) => chamarApi("PUT", c, b),
  patch:  (c, b) => chamarApi("PATCH", c, b),
  delete: (c)    => chamarApi("DELETE", c)
};
