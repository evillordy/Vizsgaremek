async function login(event) {
    event.preventDefault();

    const url = "https://localhost:7259";
    const root = "/user/login";

    const email = document.getElementById("email").value.trim();
    const password = document.getElementById("password").value;
    const rememberMe = document.getElementById("remeberme").checked;

    try {
        const response = await fetch(url + root, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ email, password })
        });

        const result = await response.json().catch(() => ({}));
        alert(result.message || (response.ok ? "Sikeres bejelentkezés" : "Hibás bejelentkezés"));

        if (!response.ok || !result.token) {
            return;
        }

        const storage = rememberMe ? localStorage : sessionStorage;
        storage.setItem("token", result.token);

        // Biztonságos JWT payload dekódolás (base64url -> base64)
        const parts = result.token.split(".");
        if (parts.length === 3) {
            const base64 = parts[1].replace(/-/g, "+").replace(/_/g, "/");
            const payload = JSON.parse(atob(base64));
            const role =
                payload.role ||
                payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] ||
                null;

            console.log("JWT payload:", payload);
            console.log("Role:", role);

            if (role) {
                storage.setItem("role", Array.isArray(role) ? role.join(",") : role);
            }
        }

        window.location.href = "./indexlogged.html";
    } catch (err) {
        console.error("Login fetch hiba:", err);
        alert("Nem sikerült elérni a szervert.");
    }
}