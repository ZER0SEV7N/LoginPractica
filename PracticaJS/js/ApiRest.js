//Funciones para obtener datos de la API REST del C# web Api
const API_URL = 'https://localhost:7252/api/usuariosApi';

document.addEventListener('DOMContentLoaded', () => {
    const ruta = window.location.pathname.toLowerCase();

    if(ruta === '/index.html' || ruta === '/')
        LoginUsuario();
    else if(ruta === '/registrar.html')
        RegistrarUsuario();
    else if (ruta === '/dashboard.html') 
        CargarDashboard();
    else if (ruta === '/recuperar.html')
        SolicitarRecuperacion();
    else if (ruta === '/resetcontrasena.html')
        ResetContrasena();

    //Funcion para login de usuario
    function LoginUsuario() {
        const formLogin = document.getElementById('formLogin');

        formLogin.addEventListener('submit', async (e) => {
            e.preventDefault();
            const email = document.getElementById('email').value;
            const pass = document.getElementById('pass').value;

            try {
                const res = await fetch(`${API_URL}/login`, {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify({ email: email, password: pass})
                })
                const data = await res.json();

                if (res.ok) {
                    alert(data.message);
                    localStorage.setItem('sesion', JSON.stringify(data.data));
                    //Redirigir a la página principal o dashboard
                    window.location.href = 'dashboard.html';
                } else {
                    alert(data.message);
                }
                
            } catch (error) {
                alert('Error del sistema');
                console.error('Error al iniciar sesión:', error);
            }
        }); 
    }

    //Funcion para cargar datos del dashboard
    function CargarDashboard() {
        const usuario = JSON.parse(localStorage.getItem('sesion'));
        if(!usuario) {
            alert('No has iniciado sesión. Redirigiendo al inicio de sesión...');
            window.location.href = 'index.html';
            return;
        }

        document.querySelector('h4 strong').textContent = `${usuario.nombre} ${usuario.apellido}`;
        document.querySelectorAll('.bg-light p')[0].innerHTML = `<span class="fw-bold text-secondary">DNI:</span> ${usuario.dni}`;
        document.querySelectorAll('.bg-light p')[1].innerHTML = `<span class="fw-bold text-secondary">Correo:</span> ${usuario.email}`;

        const btnCerrarSesion = document.querySelector('.btn-danger');
        btnCerrarSesion.addEventListener('click', (e) => {
            e.preventDefault();
            localStorage.removeItem('sesion');
            window.location.href = 'index.html';
        });
    }


    //Funcion para registrar usuario
    function RegistrarUsuario() {
        const formRegistro = document.getElementById('formRegistro');

        formRegistro.addEventListener('submit', async (e) => {
            e.preventDefault();
            const nombre = document.getElementById('nombre').value;
            const apellido = document.getElementById('apellido').value;
            const dni = document.getElementById('dni').value;
            const email = document.getElementById('email').value;
            const pass = document.getElementById('pass').value;

            try{
                const res = await fetch(`${API_URL}/registrar`, {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify({ nombre, apellido, dni, email, pass })
                })
                const data = await res.json();
                if (res.ok) {
                    alert(data.message);
                    //Redirigir a la página de inicio de sesión
                    window.location.href = 'index.html';
                } else 
                    alert(data.message);
                

            } catch (error) {
                alert('Error del sistema');
                console.error('Error al registrar usuario:', error);
            }
        });
    }

    function SolicitarRecuperacion() {
        const formRecuperar = document.getElementById('formRecuperar');
        if(!formRecuperar) return;

        formRecuperar.addEventListener('submit', async (e) => {
            e.preventDefault();
            const email = document.getElementById('email').value;

            try {
                const res = await fetch(`${API_URL}/solicitarRecuperacion`, {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify({ email: email })
                })
                const data = await res.json();
                if (res.ok) {
                    alert(data.message);
                    document.getElementById('email').value = ''; 
                    //Redirigir a la página de inicio de sesión
                    window.location.href = 'index.html';
                } else {
                    alert(data.message);
                }
            } catch (error) {
                alert('Error del sistema');
                console.error('Error al recuperar contraseña:', error);
            }
        });
    }

    function ResetContrasena() {
        const formReset = document.getElementById('formReset');
        if(!formReset) return;

        const urlParams = new URLSearchParams(window.location.search);
        const token = urlParams.get('token');

        if (!token) {
            alert('Enlace inválido o sin autorización. Serás redirigido.');
            window.location.href = 'index.html';
            return;
        }

        formReset.addEventListener('submit', async (e) => {
            e.preventDefault();
            const passNueva = document.getElementById('passNueva').value;

            try{
                const res = await fetch(`${API_URL}/resetContrasena`, {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify({ token: token, passNueva: passNueva })
                });
                const data = await res.json();
                if(res.ok){
                    alert(data.message);
                    //Redirigir a la página de inicio de sesión
                    window.location.href = 'index.html';
                } else
                    alert(data.message);
            } catch (error) {
                alert('Error del sistema');
                console.error('Error al resetear contraseña:', error);
            }
        });
    }
});
