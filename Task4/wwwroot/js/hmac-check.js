const panel = document.getElementById("hmac-check");

if (panel) {
    document.getElementById("verify-hmac")
        .addEventListener("click", () => {
            const calculator = new jsSHA("SHA-256", "TEXT", {
                encoding: "UTF8",
                hmacKey: {
                    value: panel.dataset.key,
                    format: "HEX"
                }
            });

            calculator.update(panel.dataset.move);

            const calculated = calculator.getHash("HEX");
            const matches = calculated === panel.dataset.hmac;

            document.getElementById("calculated-hmac")
                .textContent = calculated;

            document.getElementById("hmac-verdict").textContent =
                matches
                    ? "HMAC совпадает с кодом раунда."
                    : "HMAC НЕ совпадает!";
        });
}