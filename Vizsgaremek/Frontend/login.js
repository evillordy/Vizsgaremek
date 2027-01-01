async function login(idk) {
    let url = "https://localhost:7259";
    let root = "/users/login";

    idk.preventDefault();
    const comunication = await fetch(url + root, {
        method: "POST",
        headers: {"Content-Type":"application/json"},
        body: JSON.stringify({
            email: document.getElementById("email").value, //nemtudom jó e formátum
            password: document.getElementById("password").value //lehet számítani fog a kis nagy betű
                })
});
const reslut = await comunication.json();
alert(reslut.message);
let container = document.getElementById("remeberme").checked;
console.log(container);
if(container == true){
    container = localStorage 
}
else{
    container = sessionStorage
}
container.setItem("token", reslut.token);
let decode = JSON.parse(atob(container.getItem("token").split(".")[1]));
console.log(decode.role);
}