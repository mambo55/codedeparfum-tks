import { useEffect, useState } from 'react';
import { createPortal } from 'react-dom';
import { getApprovedSuggestions, createPerfumeFromSuggestion, getAllBrands, getAllNotes } from '../services/adminService';
import MultiSelectDropdown from '../components/MultiSelectDropdown';
import styles from './Panel.module.css';

const AdminSuggestionsPanel = () => {
  const [suggestions, setSuggestions] = useState([]);
  const [brands, setBrands] = useState([]);
  const [notes, setNotes] = useState([]);
  const [loading, setLoading] = useState(true);

  const [activeSuggestion, setActiveSuggestion] = useState(null);
  const [formData, setFormData] = useState({ brandId: '', imageUrl: '', topNoteIds: [], middleNoteIds: [], baseNoteIds: [] });

  const fetchData = async () => {
    setLoading(true);
    try {
      const [sData, bData, nData] = await Promise.all([
        getApprovedSuggestions(),
        getAllBrands(),
        getAllNotes()
      ]);
      setSuggestions(sData);
      setBrands(bData);
      setNotes(nData);
    } catch (error) {
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const openForm = (suggestion) => {
    setActiveSuggestion(suggestion);
    setFormData({ brandId: '', imageUrl: suggestion.imageUrl || '', topNoteIds: [], middleNoteIds: [], baseNoteIds: [] });
  };

  const closeForm = () => {
    setActiveSuggestion(null);
  };

  const handleCreatePerfume = async () => {
    if (!formData.brandId) {
      alert("Morate izabrati brend!");
      return;
    }

    if (!window.confirm("Da li ste sigurni da želite da kreirate ovaj parfem u bazi?")) return;

    try {
      await createPerfumeFromSuggestion({
        suggestionId: activeSuggestion.id,
        brandId: formData.brandId,
        imageUrl: formData.imageUrl,
        topNoteIds: formData.topNoteIds,
        middleNoteIds: formData.middleNoteIds,
        baseNoteIds: formData.baseNoteIds
      });
      closeForm();
      fetchData();
    } catch (error) {
      alert(error.response?.data?.message || error.message || error);
    }
  };

  if (loading && suggestions.length === 0) return <div className={styles.loading}>Učitavanje...</div>;

  return (
    <div>
      <h2 className={styles.panelTitle}>Odobreni Predlozi (čekaju kreiranje)</h2>

      {suggestions.length === 0 ? (
        <p className={styles.emptyMessage}>Nema odobrenih predloga koji čekaju obradu.</p>
      ) : (
        <div className={styles.tableWrapper}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Naziv Parfema</th>
                <th>Brend (korisnik)</th>
                <th>Godina</th>
                <th>Note (korisnik)</th>
                <th>Opis (moderator)</th>
                <th style={{ width: '140px' }}>Akcija</th>
              </tr>
            </thead>
            <tbody>
              {suggestions.map(s => (
                <tr key={s.id}>
                  <td><strong>{s.perfumeName}</strong></td>
                  <td>{s.brandName}</td>
                  <td>{s.year}</td>
                  <td>{s.notes}</td>
                  <td>{s.moderatorDescription}</td>
                  <td>
                    <button className={styles.approveBtn} onClick={() => openForm(s)}>Kreiraj Parfem</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {activeSuggestion && createPortal(
        <div className={styles.modalOverlay}>
          <div className={styles.modalContent}>
            <h3>Kreiranje parfema: {activeSuggestion.perfumeName}</h3>
            <p className={styles.modalSubtitle}>
              Korisnik je predložio brend: <strong>{activeSuggestion.brandName}</strong><br />
              Korisnik je predložio note: <strong>{activeSuggestion.notes}</strong><br />
              Opis moderatora: <strong>{activeSuggestion.moderatorDescription}</strong>
            </p>

            <p className={styles.label} style={{ marginTop: '15px' }}>Izaberite brend iz baze:</p>
            <select
              value={formData.brandId}
              onChange={(e) => setFormData({ ...formData, brandId: e.target.value })}
              required
              className={styles.selectField}
            >
              <option value="">-- Izaberite Brend --</option>
              {brands.map(b => (
                <option key={b.id} value={b.id}>{b.name}</option>
              ))}
            </select>

            <p className={styles.label} style={{ marginTop: '15px' }}>URL Slike:</p>
            <input
              type="text"
              value={formData.imageUrl}
              onChange={(e) => setFormData({ ...formData, imageUrl: e.target.value })}
              placeholder="https://..."
              className={styles.inputField}
            />

            <div style={{ display: 'flex', flexDirection: 'column', gap: '20px', marginTop: '20px' }}>
              <div>
                <p className={styles.label}>Gornje Note (Top):</p>
                <MultiSelectDropdown
                  options={notes}
                  selectedIds={formData.topNoteIds}
                  onChange={(ids) => setFormData(prev => ({ ...prev, topNoteIds: ids }))}
                  placeholder="-- Izaberite gornje note --"
                />
              </div>

              <div>
                <p className={styles.label}>Srednje Note (Middle):</p>
                <MultiSelectDropdown
                  options={notes}
                  selectedIds={formData.middleNoteIds}
                  onChange={(ids) => setFormData(prev => ({ ...prev, middleNoteIds: ids }))}
                  placeholder="-- Izaberite srednje note --"
                />
              </div>

              <div>
                <p className={styles.label}>Bazne Note (Base):</p>
                <MultiSelectDropdown
                  options={notes}
                  selectedIds={formData.baseNoteIds}
                  onChange={(ids) => setFormData(prev => ({ ...prev, baseNoteIds: ids }))}
                  placeholder="-- Izaberite bazne note --"
                />
              </div>
            </div>

            <div className={styles.formActions}>
              <button className={styles.approveBtn} onClick={handleCreatePerfume}>Kreiraj Parfem</button>
              <button className={styles.deleteBtn} onClick={closeForm}>Otkaži</button>
            </div>
          </div>
        </div>,
        document.body
      )}
    </div>
  );
};

export default AdminSuggestionsPanel;
