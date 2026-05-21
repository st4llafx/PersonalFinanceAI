document.getElementById("employeeForm").addEventListener("submit", function (e) {

    let fullName = document.getElementById("fullName").value.trim();
    let email = document.getElementById("email").value;
    let phone = document.getElementById("phone").value;
    let password = document.getElementById("password").value;
    let confirmPassword = document.getElementById("confirmPassword").value;
    let birthDate = document.getElementById("birthDate").value;
    let gender = document.getElementById("gender").value;
    let marital = document.getElementById("marital").value;
    let city = document.getElementById("city").value;
    let department = document.getElementById("department").value;
    let position = document.getElementById("position").value;
    let salary = document.getElementById("salary").value;
    let workType = document.getElementById("workType").value;
    let startDate = document.getElementById("startDate").value;
    let skills = document.querySelectorAll(".skill:checked");
    let desc = document.getElementById("desc").value;

    // AD SOYAD
    if (!fullName || fullName[0] !== fullName[0].toUpperCase()) {
        alert("Ad Soyad ilk harfi büyük olmalı");
        e.preventDefault();
        return;
    }

    // E POSTA
    if (!email.includes("@")) {
        alert("Geçerli e-posta gir");
        e.preventDefault();
        return;
    }

    // TELEFON
    if (!/^[0-9]+$/.test(phone)) {
        alert("Telefon sadece sayı olmalı");
        e.preventDefault();
        return;
    }

    // ŞİFRE
    if (password.length < 6) {
        alert("Şifre en az 6 karakter olmalı");
        e.preventDefault();
        return;
    }

    if (password !== confirmPassword) {
        alert("Şifreler aynı olmalı");
        e.preventDefault();
        return;
    }

    // DOĞUM TARİHİ
    if (!birthDate) {
        alert("Doğum tarihi seç");
        e.preventDefault();
        return;
    }

    // CİNSİYET
    if (gender === "") {
        alert("Cinsiyet seç");
        e.preventDefault();
        return;
    }

    // MAAŞ
    if (salary < 0) {
        alert("Maaş negatif olamaz");
        e.preventDefault();
        return;
    }

    // İŞE GİRİŞ
    let today = new Date().toISOString().split("T")[0];
    if (startDate > today) {
        alert("Gelecek tarih seçilemez");
        e.preventDefault();
        return;
    }

    // YETENEK
    if (skills.length === 0) {
        alert("En az 1 yetenek seç");
        e.preventDefault();
        return;
    }

    // AÇIKLAMA
    if (desc.length > 200) {
        alert("Açıklama max 200 karakter");
        e.preventDefault();
        return;
    }
    document.getElementById("resetBtn").addEventListener("click", function () {
        document.getElementById("employeeForm").reset();
    });

});