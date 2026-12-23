// Şifre alanlarındaki göster/gizle düğmesi
document.querySelectorAll(".sifre-goster").forEach(function (dugme) {
    dugme.addEventListener("click", function () {
        const alan = dugme.parentElement.querySelector("input");
        const ikon = dugme.querySelector("i");
        const gizliydi = alan.type === "password";

        alan.type = gizliydi ? "text" : "password";
        ikon.className = gizliydi ? "bi bi-eye-slash" : "bi bi-eye";
        dugme.setAttribute("aria-label", gizliydi ? "Şifreyi gizle" : "Şifreyi göster");
        dugme.setAttribute("aria-pressed", gizliydi ? "true" : "false");
    });
});

// Fotoğraf seçilince önizleme: data-onizleme="#kutu" olan dosya alanı, seçilen resmi o kutuda gösterir.
document.querySelectorAll("input[type=file][data-onizleme]").forEach(function (alan) {
    alan.addEventListener("change", function () {
        const kutu = document.querySelector(alan.dataset.onizleme);
        const dosya = alan.files && alan.files[0];
        if (!kutu || !dosya || !dosya.type.startsWith("image/")) return;

        const resim = document.createElement("img");
        resim.className = "arac-foto";
        resim.alt = "Seçilen fotoğrafın önizlemesi";
        resim.src = URL.createObjectURL(dosya);
        kutu.replaceChildren(resim);
    });
});

// Kaydırınca görünme: ".reveal" sınıflı öğe ekrana girince "gorundu" sınıfı eklenir,
// CSS'teki geçiş animasyonu da böylece başlar.
(function () {
    const ogeler = document.querySelectorAll(".reveal");

    if (!("IntersectionObserver" in window)) {
        ogeler.forEach(function (oge) { oge.classList.add("gorundu"); });
        return;
    }

    const gozlemci = new IntersectionObserver(function (girdiler) {
        girdiler.forEach(function (girdi) {
            if (girdi.isIntersecting) {
                girdi.target.classList.add("gorundu");
                gozlemci.unobserve(girdi.target);
            }
        });
    }, { threshold: 0.12 });

    ogeler.forEach(function (oge) { gozlemci.observe(oge); });
})();

// Sayı sayma: data-say="42" olan öğe 0'dan 42'ye kadar sayar (özet ekranı).
(function () {
    const azHareket = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    document.querySelectorAll("[data-say]").forEach(function (oge) {
        const hedef = Number(oge.dataset.say);
        const onEk = oge.dataset.onek || "";
        const sonEk = oge.dataset.sonek || "";
        const bicim = new Intl.NumberFormat("tr-TR");

        if (azHareket || !hedef) {
            oge.textContent = onEk + bicim.format(hedef) + sonEk;
            return;
        }

        const sure = 900;
        const baslangic = performance.now();

        function adim(simdi) {
            const oran = Math.min((simdi - baslangic) / sure, 1);
            const yumusak = 1 - Math.pow(1 - oran, 3);
            oge.textContent = onEk + bicim.format(Math.round(hedef * yumusak)) + sonEk;
            if (oran < 1) requestAnimationFrame(adim);
        }

        requestAnimationFrame(adim);
    });
})();
