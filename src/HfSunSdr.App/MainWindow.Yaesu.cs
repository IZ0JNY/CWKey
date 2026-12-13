// CWK PRO — Yaesu edition (Daniel DA6NEL)
// SPDX-License-Identifier: GPL-3.0-or-later

using HfSunSdr.Yaesu;

namespace HfSunSdr.App
{
    public sealed partial class MainWindow
    {
        /// <summary>
        /// Porta CAT «Automatica»: quando la radio risponde, porta e velocità trovate restano salvate,
        /// così al prossimo avvio non si cerca più (se la porta non si apre più, si cerca di nuovo).
        /// Solo nell'edizione CWK for Yaesu.
        /// </summary>
        private void YaesuRemember()
        {
            if (!HfSunSdr.Brand.OnlyYaesu || !_s.IsFtdx10 || !string.IsNullOrWhiteSpace(_s.YaesuCatPort)) return;
            if (_engine.Tci is not YaesuClient y || !y.Ready || y.CatPortName.Length == 0) return;
            _s.YaesuCatPort = y.CatPortName;
            if (y.CatBaud > 0) _s.YaesuBaud = y.CatBaud;
            _s.Save();
            string dev = y.Device.Length > 0 ? y.Device : "Yaesu";
            string at = $"{y.CatPortName} {y.CatBaud}";
            Flash(Lang.T($"{dev} · {at} (salvata, al prossimo avvio senza ricerca)", $"{dev} · {at} (saved, next start without search)", $"{dev} · {at} (guardado, el próximo inicio sin búsqueda)",
                $"{dev} · {at} (enregistré, prochain démarrage sans recherche)", $"{dev} · {at} (сохранено, при следующем запуске без поиска)", $"{dev} · {at} (gespeichert, nächster Start ohne Suche)"), 8);
            Log(Lang.T($"CAT: {dev} trovata su {at}, porta salvata", $"CAT: {dev} found on {at}, port saved", $"CAT: {dev} encontrada en {at}, puerto guardado",
                $"CAT : {dev} trouvée sur {at}, port enregistré", $"CAT: {dev} найден на {at}, порт сохранён", $"CAT: {dev} gefunden auf {at}, Port gespeichert"));
        }
    }
}
