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

// Rezervasyon formu: tarihler değiştikçe gün sayısı ve toplam ücret anında hesaplanır.
// (Bu yalnızca bilgi içindir; kaydedilen ücreti sunucu yeniden hesaplar.)
document.querySelectorAll("form[data-ucret-hesapla]").forEach(function (form) {
    const gunluk = Number(form.dataset.gunluk);
    const baslangic = form.querySelector("[data-tarih=baslangic]");
    const bitis = form.querySelector("[data-tarih=bitis]");
    const gunAlani = form.querySelector("[data-gun]");
    const toplamAlani = form.querySelector("[data-toplam]");
    const para = new Intl.NumberFormat("tr-TR", { maximumFractionDigits: 2 });

    function hesapla() {
        const b = baslangic.valueAsDate;
        const s = bitis.valueAsDate;
        const gun = b && s ? Math.round((s - b) / 86400000) : 0;

        if (gun > 0) {
            gunAlani.textContent = gun + " gün";
            toplamAlani.textContent = para.format(gun * gunluk) + " ₺";
            toplamAlani.classList.remove("guncellendi");
            void toplamAlani.offsetWidth; // animasyonu yeniden başlatmak için
            toplamAlani.classList.add("guncellendi");
        } else {
            gunAlani.textContent = "—";
            toplamAlani.textContent = "—";
        }

        // İade tarihi alış tarihinden önce seçilemesin
        if (baslangic.value) bitis.min = baslangic.value;
    }

    baslangic.addEventListener("change", hesapla);
    bitis.addEventListener("change", hesapla);
    hesapla();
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
