import { useEffect, useState } from 'react';
import { createPerfume, updatePerfume, deletePerfume, getAllBrands, getAllNotes } from '../services/adminService';
import { getPerfumes } from '../services/perfumeService';
import MultiSelectDropdown from '../components/MultiSelectDropdown';
import styles from './Panel.module.css';

const AdminPerfumesPanel = () => {
  const [perfumes, setPerfumes] = useState([]);
  const [brands, setBrands] = useState([]);
  const [notes, setNotes] = useState([]);
  const [loading, setLoading] = useState(true);

  const [formData, setFormData] = useState({ name: '', brandId: '', year: new Date().getFullYear(), description: '', imageUrl: '', topNoteIds: [], middleNoteIds: [], baseNoteIds: [] });
  const [editingId, setEditingId] = useState(null);
  const [searchTerm, setSearchTerm] = useState('');
  const [page, setPage] = useState(1);
  const pageSize = 10;

  const fetchPerfumesOnly = async (currentPage = page) => {
    try {
      const pData = await getPerfumes({
        pageSize,
        pageNumber: currentPage,
        searchTerm: searchTerm || undefined
      });
      setPerfumes(pData);
    } catch (error) {
      console.error(error);
    }
  };

  useEffect(() => {
    const fetchInitialData = async () => {
      setLoading(true);
      try {
        const [bData, nData] = await Promise.all([
          getAllBrands(),
          getAllNotes()
        ]);
        setBrands(bData);
        setNotes(nData);
      } catch (error) {
        console.error(error);
      } finally {
        setLoading(false);
      }
    };
    fetchInitialData();
  }, []);

  useEffect(() => {
    setPage(1);
    const delayDebounceFn = setTimeout(() => {
      fetchPerfumesOnly(1);
    }, 500);

    return () => clearTimeout(delayDebounceFn);
  }, [searchTerm]);

  useEffect(() => {
    if (searchTerm === '') {
      fetchPerfumesOnly(page);
    }
  }, [page]);

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };



  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!formData.brandId) {
      alert("Morate izabrati brend!");
      return;
    }

    try {
      if (editingId) {
        await updatePerfume(editingId, { id: editingId, ...formData });
      } else {
        await createPerfume(formData);
      }
      setFormData({ name: '', brandId: '', year: new Date().getFullYear(), description: '', imageUrl: '', topNoteIds: [], middleNoteIds: [], baseNoteIds: [] });
      setEditingId(null);
      fetchPerfumesOnly();
    } catch (error) {
      alert(error);
    }
  };

  const handleEdit = (perfume) => {
    setEditingId(perfume.id);
    setFormData({
      name: perfume.name,
      brandId: perfume.brandId || '',
      year: perfume.year,
      description: perfume.description || '',
      imageUrl: perfume.imageUrl || '',
      topNoteIds: perfume.notes?.filter(n => n.category === 'Top').map(n => n.id) || [],
      middleNoteIds: perfume.notes?.filter(n => n.category === 'Middle').map(n => n.id) || [],
      baseNoteIds: perfume.notes?.filter(n => n.category === 'Base').map(n => n.id) || []
    });
  };

  const handleDelete = async (id) => {
    if (!window.confirm("Da li ste sigurni da želite trajno da obrišete ovaj parfem?")) return;
    try {
      await deletePerfume(id);
      fetchPerfumesOnly();
    } catch (error) {
      alert(error);
    }
  };

  if (loading && perfumes.length === 0) return <div className={styles.loading}>Učitavanje...</div>;

  return (
    <div>
      <h2 className={styles.panelTitle}>Upravljanje Parfemima</h2>

      <form onSubmit={handleSubmit} className={styles.adminForm}>
        <h3>{editingId ? "Izmeni Parfem" : "Dodaj Novi Parfem"}</h3>

        <div className={styles.formGrid}>
          <input type="text" name="name" placeholder="Ime Parfema" value={formData.name} onChange={handleChange} required className={styles.inputField} />

          <select name="brandId" value={formData.brandId} onChange={handleChange} required className={styles.selectField}>
            <option value="">-- Izaberite Brend --</option>
            {brands.map(b => (
              <option key={b.id} value={b.id}>{b.name}</option>
            ))}
          </select>

          <input type="number" name="year" placeholder="Godina" value={formData.year} onChange={handleChange} required className={styles.inputField} />
          <input type="text" name="imageUrl" placeholder="URL Slike" value={formData.imageUrl} onChange={handleChange} className={styles.inputField} />

          <div className={styles.fullWidth} style={{ display: 'flex', flexDirection: 'column', gap: '20px' }}>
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

          <textarea name="description" placeholder="Opis" value={formData.description} onChange={handleChange} rows="3" required className={`${styles.textarea} ${styles.fullWidth}`}></textarea>

          <div className={styles.formActions}>
            <button type="submit" className={styles.approveBtn}>{editingId ? "Sačuvaj Izmene" : "Dodaj"}</button>
            {editingId && (
              <button type="button" className={styles.deleteBtn} onClick={() => { setEditingId(null); setFormData({ name: '', brandId: '', year: new Date().getFullYear(), description: '', imageUrl: '', topNoteIds: [], middleNoteIds: [], baseNoteIds: [] }); }}>
                Otkaži
              </button>
            )}
          </div>
        </div>
      </form>
      <div style={{ marginBottom: '15px', display: 'flex', justifyContent: 'flex-start' }}>
        <input
          type="text"
          placeholder="Pretraga parfema..."
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          className={styles.inputField}
          style={{ width: '300px' }}
        />
      </div>

      <div className={styles.tableWrapper}>
        <table className={styles.table}>
          <thead>
            <tr>
              <th>Slika</th>
              <th>Ime</th>
              <th>Brend</th>
              <th>Godina</th>
              <th>Ocena</th>
              <th style={{ width: '180px' }}>Akcije</th>
            </tr>
          </thead>
          <tbody>
            {perfumes.map(p => (
              <tr key={p.id}>
                <td>
                  <img src={p.imageUrl || '/default-perfume.png'} alt={p.name} style={{ width: '40px', height: '40px', objectFit: 'contain' }}
                    onError={(e) => { e.target.onerror = null; e.target.src = '/src/assets/default-perfume.png'; }} />
                </td>
                <td>{p.name}</td>
                <td>{p.brandName}</td>
                <td>{p.year}</td>
                <td>{p.averageRating}</td>
                <td>
                  <div className={styles.actionButtons}>
                    <button className={styles.approveBtn} onClick={() => handleEdit(p)}>Izmeni</button>
                    <button className={styles.rejectBtn} onClick={() => handleDelete(p.id)}>Obriši</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <div style={{ display: 'flex', justifyContent: 'center', gap: '15px', marginTop: '20px', alignItems: 'center' }}>
        <button
          onClick={() => setPage(p => Math.max(1, p - 1))}
          disabled={page === 1}
          style={{ padding: '8px 16px', background: page === 1 ? '#333' : '#D4AF37', color: page === 1 ? '#888' : '#121212', border: 'none', borderRadius: '4px', cursor: page === 1 ? 'not-allowed' : 'pointer' }}
        >
          Prethodna
        </button>
        <span style={{ color: '#D4AF37', fontWeight: 'bold' }}>Strana {page}</span>
        <button
          onClick={() => setPage(p => p + 1)}
          disabled={perfumes.length < pageSize}
          style={{ padding: '8px 16px', background: perfumes.length < pageSize ? '#333' : '#D4AF37', color: perfumes.length < pageSize ? '#888' : '#121212', border: 'none', borderRadius: '4px', cursor: perfumes.length < pageSize ? 'not-allowed' : 'pointer' }}
        >
          Sledeća
        </button>
      </div>
    </div>
  );
};

export default AdminPerfumesPanel;
