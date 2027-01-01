async function reg(event) {
    event.preventDefault();

    const url = "https://localhost:7259";
    const root = "/user/NewUser"; // egyes szám: user, és egyezik a NewUser-rel

    const username = document.getElementById("username").value.trim();
    const email = document.getElementById("email").value.trim();
    const pw = document.getElementById("pw").value;
    const pw2 = document.getElementById("pw2").value;

    if (pw !== pw2) {
        alert("A két jelszó nem egyezik!");
        return;
    }

    const payload = {
        userName: username, // System.Text.Json alapból camelCase-t vár (UserName -> userName)
        email: email,
        password: pw,
        passwordAgain: pw2
    };

    try {
        const response = await fetch(url + root, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(payload)
        });

        const text = await response.text();
        let data = {};
        try {
            data = text ? JSON.parse(text) : {};
        } catch {
            data = { message: text };
        }

        if (!response.ok) {
            alert(`Hiba (${response.status}): ${data.message || data.title || text || "Sikertelen regisztráció"}`);
            return;
        }

        alert(data.message || "Sikeres regisztráció!");
        window.location.href = "./login.html";
    } catch (err) {
        console.error("Fetch hiba:", err);
        alert("Nem sikerült elérni a backendet.");
    }
}