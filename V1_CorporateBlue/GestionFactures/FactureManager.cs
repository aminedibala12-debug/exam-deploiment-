using System;
using System.Collections.Generic;
using System.Linq;

namespace GestionFactures
{
    public class FactureManager
    {
        private List<Facture> _factures = new List<Facture>();
        private int _nextId = 1;

        public FactureManager()
        {
            // Seed sample data
            Add(new Facture { Numero = "FAC-001", Date = DateTime.Today.AddDays(-10), Montant = 15000, Devise = "MAD", DelaiPaiement = "30 jours", MoyenPaiement = "Virement", Observation = "Facture initiale" });
            Add(new Facture { Numero = "FAC-002", Date = DateTime.Today.AddDays(-5), Montant = 8500.50m, Devise = "EUR", DelaiPaiement = "15 jours", MoyenPaiement = "Chèque", Observation = "" });
            Add(new Facture { Numero = "FAC-003", Date = DateTime.Today, Montant = 3200, Devise = "MAD", DelaiPaiement = "Immédiat", MoyenPaiement = "Espèces", Observation = "Urgent" });
        }

        public List<Facture> GetAll() => _factures.ToList();

        public Facture GetById(int id) => _factures.FirstOrDefault(f => f.Id == id);

        public void Add(Facture f)
        {
            f.Id = _nextId++;
            _factures.Add(f);
        }

        public void Update(Facture updated)
        {
            var existing = _factures.FirstOrDefault(f => f.Id == updated.Id);
            if (existing == null) return;
            existing.Numero = updated.Numero;
            existing.Date = updated.Date;
            existing.Montant = updated.Montant;
            existing.Devise = updated.Devise;
            existing.DelaiPaiement = updated.DelaiPaiement;
            existing.MoyenPaiement = updated.MoyenPaiement;
            existing.Observation = updated.Observation;
        }

        public void Delete(int id)
        {
            var f = _factures.FirstOrDefault(x => x.Id == id);
            if (f != null) _factures.Remove(f);
        }
    }
}
