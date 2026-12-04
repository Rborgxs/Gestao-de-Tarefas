if (Sessao.token()) window.location.href = "app.html";

const alerta = document.getElementById("alerta");

function mostrarAlerta(texto, tipo = "danger") {
  alerta.innerHTML = `<div class="alert alert-${tipo} alert-dismissible" role="alert"><span></span>
    <button type="button" class="btn-close" data-bs-dismiss="alert"></button></div>`;
  alerta.querySelector("span").textContent = texto;
}

document.getElementById("form-login").addEventListener("submit", async (ev) => {
  ev.preventDefault();
  try {
    const dados = await Api.post("/auth/login", {
      email: document.getElementById("login-email").value,
      senha: document.getElementById("login-senha").value
    });
    Sessao.salvar(dados.token, dados.usuario);
    window.location.href = "app.html";
  } catch (e) { mostrarAlerta(e.message); }
});

document.getElementById("form-cadastro").addEventListener("submit", async (ev) => {
  ev.preventDefault();
  try {
    await Api.post("/usuarios", {
      nome: document.getElementById("cad-nome").value,
      email: document.getElementById("cad-email").value,
      senha: document.getElementById("cad-senha").value
    });
    mostrarAlerta("Conta criada! Agora faça login na aba 'Entrar'.", "success");
    document.getElementById("login-email").value = document.getElementById("cad-email").value;
    ev.target.reset();
    bootstrap.Tab.getOrCreateInstance(document.querySelector('[data-bs-target="#aba-login"]')).show();
  } catch (e) { mostrarAlerta(e.message); }
});
