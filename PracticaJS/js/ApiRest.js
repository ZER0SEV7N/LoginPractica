//Funciones para obtener datos de la API REST del C# web Api
const API_URL = 'https://localhost:7252/api/usuariosApi';

document.addEventListener('DOMContentLoaded', () => {
    const ruta = window.location.pathname.toLowerCase();

    if(ruta === '/index.html' || ruta === '/')
        LoginUsuario();
    else if(ruta === '/registrar.html')
        RegistrarUsuario();
    else if (ruta === '/recuperar.html')
        RecuperarContrasena();
    else if (ruta === '/dashboard.html') 
        cargarDashboard();
    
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
                    alert('Inicio de sesión exitoso');
                    localStorage.setItem('sesion', JSON.stringify(data.data));
                    //Redirigir a la página principal o dashboard
                    window.location.href = 'dashboard.html';
                } else {
                    alert(data.message || 'Error al iniciar sesión. Por favor, verifica tus credenciales e intenta nuevamente.');
                }
                
            } catch (error) {
                alert('Error del sistema');
                console.error('Error al iniciar sesión:', error);
            }
        }); 
    }

    //Funcion para cargar datos del dashboard
    function cargarDashboard() {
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
                    alert('Registro exitoso');
                    //Redirigir a la página de inicio de sesión
                    window.location.href = 'index.html';
                } 

            } catch (error) {
                alert('Error del sistema');
                console.error('Error al registrar usuario:', error);
            }
        });
    }

    function RecuperarContrasena() {
        const formRecuperar = document.getElementById('formRecuperar');
        
        formRecuperar.addEventListener('submit', async (e) => {
            e.preventDefault();
            const email = document.getElementById('email').value;
            const passActual = document.getElementById('passActual').value;
            const passNueva = document.getElementById('passNueva').value;

            try {
                const res = await fetch(`${API_URL}/recuperar`, {
                    method: 'PATCH',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify({ email, passActual, passNueva })
                })
                const data = await res.json();
                if (res.ok) {
                    alert('Contraseña actualizada exitosamente');
                    //Redirigir a la página de inicio de sesión
                    window.location.href = 'index.html';
                }
            } catch (error) {
                alert('Error del sistema');
                console.error('Error al recuperar contraseña:', error);
            }
        });
    }
});
