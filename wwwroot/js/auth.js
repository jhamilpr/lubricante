const API_BASE = '/api/Auth';

// --- Tabs ---
function mostrarLogin() {
  document.getElementById('form-login').classList.remove('hidden');
  document.getElementById('form-registro').classList.add('hidden');
  document.getElementById('tab-login').className =
    'flex-1 py-2.5 px-4 rounded-lg text-sm font-semibold transition-all duration-200 bg-primary-600 text-white shadow-md shadow-primary-900/20';
  document.getElementById('tab-registro').className =
    'flex-1 py-2.5 px-4 rounded-lg text-sm font-semibold transition-all duration-200 text-gray-500 hover:text-gray-700';
  ocultarAlerta();
}

function mostrarRegistro() {
  document.getElementById('form-registro').classList.remove('hidden');
  document.getElementById('form-login').classList.add('hidden');
  document.getElementById('tab-registro').className =
    'flex-1 py-2.5 px-4 rounded-lg text-sm font-semibold transition-all duration-200 bg-primary-600 text-white shadow-md shadow-primary-900/20';
  document.getElementById('tab-login').className =
    'flex-1 py-2.5 px-4 rounded-lg text-sm font-semibold transition-all duration-200 text-gray-500 hover:text-gray-700';
  ocultarAlerta();
}

// --- Mostrar/ocultar contraseña ---
function togglePass(inputId, btn) {
  const input = document.getElementById(inputId);
  const icon = btn.querySelector('.eye-icon');
  if (input.type === 'password') {
    input.type = 'text';
    icon.innerHTML = `
      <path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94"/>
      <path d="M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19"/>
      <line x1="1" y1="1" x2="23" y2="23"/>`;
  } else {
    input.type = 'password';
    icon.innerHTML = `
      <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/>
      <circle cx="12" cy="12" r="3"/>`;
  }
}

// --- Indicador de fuerza de contraseña ---
function verificarClave() {
  const pwd = document.getElementById('reg-clave').value;
  const barras = ['f1', 'f2', 'f3'].map(id => document.getElementById(id));
  const texto = document.getElementById('f-texto');

  let fuerza = 0;
  if (pwd.length >= 6) fuerza++;
  if (/[A-Z]/.test(pwd) || /[0-9]/.test(pwd)) fuerza++;
  if (/[^A-Za-z0-9]/.test(pwd) && pwd.length >= 8) fuerza++;

  const colores = ['bg-red-500', 'bg-yellow-500', 'bg-green-500'];
  const textos = ['', 'Débil', 'Regular', 'Segura'];
  const coloresTexto = ['', 'text-red-400', 'text-yellow-400', 'text-green-400'];

  barras.forEach((b, i) => {
    b.className = 'h-1 flex-1 rounded-full transition-all duration-300 ' +
      (i < fuerza ? colores[fuerza - 1] : 'bg-gray-700');
  });

  texto.textContent = pwd.length > 0 ? textos[fuerza] : '';
  texto.className = 'text-xs mt-1 ' + (coloresTexto[fuerza] || 'text-gray-600');
}

// --- Alertas ---
function mostrarAlerta(mensaje, tipo) {
  const alerta = document.getElementById('alerta');
  const esError = tipo === 'error';
  alerta.className = 'mb-5 p-4 rounded-xl text-sm font-medium fade-in flex items-center gap-3 ' +
    (esError
      ? 'bg-red-500/10 border border-red-500/20 text-red-400'
      : 'bg-green-500/10 border border-green-500/20 text-green-400');
  alerta.innerHTML = `
    <svg class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
      ${esError
        ? '<circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/>'
        : '<path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/>'}
    </svg>
    <span>${mensaje}</span>`;
  alerta.classList.remove('hidden');
}

function ocultarAlerta() {
  document.getElementById('alerta').classList.add('hidden');
}

// --- Estado del botón ---
function setBtnLoading(btnId, textId, loading, textoOriginal) {
  const btn = document.getElementById(btnId);
  btn.disabled = loading;
  document.getElementById(textId).innerHTML = loading
    ? `<span class="spinner mr-2"></span> Procesando...`
    : textoOriginal;
  btn.classList.toggle('opacity-75', loading);
  btn.classList.toggle('cursor-not-allowed', loading);
}

// --- LOGIN ---
async function handleLogin(event) {
  event.preventDefault();
  ocultarAlerta();

  const correo = document.getElementById('login-correo').value.trim();
  const clave  = document.getElementById('login-clave').value;

  setBtnLoading('btn-login', 'btn-login-text', true);

  try {
    const res  = await fetch(`${API_BASE}/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ correo, clave })
    });
    const data = await res.json();

    if (res.ok && data.exito) {
      localStorage.setItem('token', data.token);
      localStorage.setItem('usuario', JSON.stringify(data.usuario));
      mostrarAlerta(`¡Bienvenido, ${data.usuario.nombres}! Redirigiendo...`, 'exito');
      setTimeout(() => window.location.href = '/dashboard.html', 1400);
    } else {
      mostrarAlerta(data.mensaje || 'Error al iniciar sesión', 'error');
    }
  } catch {
    mostrarAlerta('No se pudo conectar con el servidor.', 'error');
  } finally {
    setBtnLoading('btn-login', 'btn-login-text', false, 'Iniciar Sesión');
  }
}

// --- REGISTRO ---
async function handleRegistro(event) {
  event.preventDefault();
  ocultarAlerta();

  const nombres  = document.getElementById('reg-nombres').value.trim();
  const apellidos = document.getElementById('reg-apellidos').value.trim();
  const correo   = document.getElementById('reg-correo').value.trim();
  const clave    = document.getElementById('reg-clave').value;
  const confirm  = document.getElementById('reg-clave-confirm').value;

  if (clave !== confirm) {
    mostrarAlerta('Las contraseñas no coinciden', 'error');
    return;
  }

  setBtnLoading('btn-registro', 'btn-registro-text', true);

  try {
    const res  = await fetch(`${API_BASE}/registro`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ nombres, apellidos, correo, clave })
    });
    const data = await res.json();

    if ((res.ok || res.status === 201) && data.exito) {
      localStorage.setItem('token', data.token);
      localStorage.setItem('usuario', JSON.stringify(data.usuario));
      mostrarAlerta(`¡Cuenta creada! Bienvenido, ${data.usuario.nombres}.`, 'exito');
      setTimeout(() => window.location.href = '/dashboard.html', 1400);
    } else {
      mostrarAlerta(data.mensaje || 'Error al crear la cuenta', 'error');
    }
  } catch {
    mostrarAlerta('No se pudo conectar con el servidor.', 'error');
  } finally {
    setBtnLoading('btn-registro', 'btn-registro-text', false, 'Crear Cuenta');
  }
}

// Redirigir si ya hay sesión
if (localStorage.getItem('token')) {
  window.location.href = '/dashboard.html';
}
