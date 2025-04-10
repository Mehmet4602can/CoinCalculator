$(function () {
    Notiflix.Notify.init({
        width: '280px',
        position: 'right-top',
        distance: '10px',
        opacity: 0.9,
        borderRadius: '8px',
        timeout: 3000,
    });


    loadCoins();

    // Coin listesini çek
    function loadCoins() {
        Notiflix.Loading.hourglass('Coin Listesi Yükleniyor...');
        $.ajax({
            url: "https://api.binance.com/api/v3/ticker/price",
            type: "GET",
            success: function (data) {
                Notiflix.Loading.remove();
                $(".coin-select").each(function () {
                    let select = $(this);
                    let seciliCoin = select.val();
                    select.empty();
                    select.append('<option value="">Seçiniz</option>');

                    data.forEach(function (coin) {
                        if (coin.symbol.endsWith("USDT")) {
                            let option = `<option value="${coin.symbol}">${coin.symbol.replace("USDT", "")}</option>`;
                            select.append(option);
                        }
                    });

                    if (seciliCoin) {
                        select.val(seciliCoin);
                    }
                });
                Notiflix.Notify.success('Coin Listesi Güncellendi!');
            },
            error: function () {
                Notiflix.Loading.remove();
                Notiflix.Report.failure(
                    'Başarısız!',
                    'Coin listesini çekerken hata oluştu!',
                    'Tamam'
                );
            }
        });
    }

    // Yeni satır ekleme fonksiyonu
    function addNewRow() {
        let newRow = `
        <tr>
            <td>
                <button class="btn btn-danger remove-row">-</button>
            </td>
            <td>
                <select class="form-control coin-select">
                    <option value="">Seçiniz</option>
                </select>
            </td>
            <td><input type="number" class="form-control toplam-fiyat"></td>
            <td><input type="number" class="form-control alis-fiyat"></td>
            <td><input type="text" class="form-control miktar" readonly></td>
            <td><input type="text" class="form-control guncel-fiyat" readonly></td>
            <td><input type="text" class="form-control kar-zarar" readonly></td>
            <td><input type="text" class="form-control kz-orani" readonly></td>
            <td><input type="text" class="form-control sifira-kurtarma" readonly></td>
            <td><input type="number" class="form-control olasi-durum"></td>
            <td><input type="text" class="form-control zirve" readonly></td>
        </tr>`;

        $("#coinTable").append(newRow);
    }

    $(document).on("change", ".coin-select", function () {
        let selectedCoin = $(this).val();
        let row = $(this).closest("tr");

        if (selectedCoin) {
            Notiflix.Loading.circle('Fiyat Alınıyor...');
            $.ajax({
                url: `https://api.binance.com/api/v3/ticker/price?symbol=${selectedCoin}`,
                type: "GET",
                success: function (data) {
                    Notiflix.Loading.remove();
                    row.find(".guncel-fiyat").val(parseFloat(data.price).toFixed(8));
                    hesaplaKarZarar(row);
                    Notiflix.Notify.success(`${selectedCoin} fiyatı güncellendi!`);
                },
                error: function () {
                    Notiflix.Loading.remove();
                    Notiflix.Report.failure('Başarısız!', 'Güncel Fiyat Alınamadı!', 'Tamam');
                }
            });
        }
    });

    $(document).on("input", ".toplam-fiyat, .alis-fiyat", function () {
        let row = $(this).closest("tr");
        let toplamFiyat = parseFloat(row.find(".toplam-fiyat").val()) || 0;
        let alisFiyat = parseFloat(row.find(".alis-fiyat").val()) || 0;

        if (alisFiyat > 0) {
            let miktar = toplamFiyat / alisFiyat;
            row.find(".miktar").val(miktar.toFixed(6));
        } else {
            row.find(".miktar").val("");
        }

        hesaplaKarZarar(row);
    });

    function hesaplaKarZarar(row) {
        let miktar = parseFloat(row.find(".miktar").val()) || 0;
        let alisFiyat = parseFloat(row.find(".alis-fiyat").val()) || 0;
        let guncelFiyat = parseFloat(row.find(".guncel-fiyat").val()) || 0;
        let olasiFiyat = parseFloat(row.find(".olasi-durum").val()) || 0;
        if (alisFiyat > 0 && miktar > 0 && guncelFiyat > 0) {

            let toplamFiyat = alisFiyat * miktar;
            let guncelToplam = guncelFiyat * miktar;
            let karZarar = guncelToplam - toplamFiyat;
            let kzOrani = (karZarar / toplamFiyat) * 100;

            let fark = alisFiyat - guncelFiyat
            let sifiraKurtarma = 100 * (fark / guncelFiyat);
            let zirve = (olasiFiyat - alisFiyat) * miktar;

            row.find(".kar-zarar").val(karZarar.toFixed(8));
            row.find(".kz-orani").val(kzOrani.toFixed(8) + " %");
            row.find(".sifira-kurtarma").val(sifiraKurtarma.toFixed(8) + " %");

            if (olasiFiyat <= 0) {
                row.find(".zirve").val("");
            } else {
                row.find(".zirve").val(zirve.toFixed(8));
            }
        } else {
            row.find(".kar-zarar, .kz-orani, .sifira-kurtarma, .zirve").val("");
        }
    }



    $(document).on("input", ".olasi-durum", function () {
        let row = $(this).closest("tr");
        hesaplaKarZarar(row);
    });

    $(".add-row").click(function () {
        addNewRow();
        loadCoins();
        Notiflix.Notify.success("Yeni Satır Eklendi!");
    });
    $(document).on("click", ".remove-row", function () {
        $(this).closest("tr").remove();
        Notiflix.Notify.warning("Satır silindi!");
    });

});
