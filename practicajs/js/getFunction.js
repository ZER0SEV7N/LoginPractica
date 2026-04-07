const URL = "http://localhost:44363/api"
export const Login = async (email, password) => {
    try{
        const res = await fetch($`{URL}/login`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"  
            },
            body: JSON.stringify({email, password})
        })
        const data = await res.json();
        if(res.ok)
            return data;
        else
            throw new error(data.message || "Error al iniciar sesion");
    } catch (error){
        console.error("Ocurrio un error al iniciar sesion: ", error);
    }
}

export const Register = async (nombre, apellido, dni, email, password) => {
    try{
        const res = await fetch(`${URL}/registro`,{
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({nombre, apellido, dni, email, password})
        })
        const data = await res.json();
        if(res.ok)
            return data;
        else
            throw new error(data.message || "Error al registrar usuario");
    } catch (error){
        console.error("Ocurrio un error al registrar usuario: ", error);
    }
}