import {Login, Register} from "./getFunction.js";

document.addEventListener("DOMContentLoaded", () => {
    const loginForm = document.getElementById("LoginForm");
    const registerForm = document.getElementById("registrarForm");
    const dashboard = document.getElementById("Dashboard");
    if(loginForm){
        loginForm.addEventListener("submit", async(e) =>{
            e.preventDefault();
            const email = document.getElementById("email").value;
            const password = document.getElementById("pass").value;
            const result = await Login(email, password);
            if(result){
                alert("Inicio de sesion exitoso");
                renderizarDashboard(result);
            } else{
                alert("Contraseña o email incorrecto");
            }
        })
    } else if(registerForm) {
        registerForm.addEventListener("submit", async(e) => {
            e.preventDefault();
            const nombre = document.getElementById("nombre").value;
            const apellido = document.getElementById("apellido").value;
            const dni = document.getElementById("dni").value;
            const email = document.getElementById("email").value;
            const password = document.getElementById("pass").value;
            const result = await Register(nombre, apellido, dni, email, password);
            if(result){
                alert("Registro exitoso");
                window.location.href = "index.html";
            } else {
                alert("Error al registrar usuario");
            }
        })
    }

    function renderizarDashboard(data){
        dashboard.innerHTML = `
            <h1>Bienvenido, ${data.nombre} ${data.apellido}</h1>
            <p>Email: ${data.email}</p>
            <p>DNI: ${data.dni}</p>
        `;
        const logoutBtn = document.getElementById("logout");
        logoutBtn.addEventListener("click", () => {
            dashboard.innerHTML = "";
            alert("Sesion cerrada");
        });
    };
});