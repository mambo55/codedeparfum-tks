import { useEffect, useState } from 'react';
import { getAllBrands, createBrand, updateBrand, deleteBrand } from '../services/adminService';
import styles from './Panel.module.css';

const AdminBrandsPanel = () => {
  const [brands, setBrands] = useState([]);
  const [loading, setLoading] = useState(true);

  const [formData, setFormData] = useState({ name: '' });
  const [editingId, setEditingId] = useState(null);

  const fetchBrands = async () => {
    setLoading(true);
    try {
      const data = await getAllBrands();
      setBrands(data);
    } catch (error) {
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchBrands();
  }, []);

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editingId) {
        await updateBrand(editingId, { id: editingId, ...formData });
      } else {
        await createBrand(formData);
      }
      setFormData({ name: '' });
      setEditingId(null);
      fetchBrands();
    } catch (error) {
      alert(error);
    }
  };

  const handleEdit = (brand) => {
    setEditingId(brand.id);
    setFormData({ name: brand.name });
  };

  const handleDelete = async (id) => {
    if (!window.confirm("Da li ste sigurni da želite da obrišete ovaj brend? Ovo može uticati na parfeme!")) return;
    try {
      await deleteBrand(id);
      fetchBrands();
    } catch (error) {
      alert(error);
    }
  };

  if (loading && brands.length === 0) return <div className={styles.loading}>Učitavanje...</div>;

  return (
    <div>
      <h2 className={styles.panelTitle}>Upravljanje Brendovima</h2>

      <form onSubmit={handleSubmit} className={styles.adminForm}>
        <h3>{editingId ? "Izmeni Brend" : "Dodaj Novi Brend"}</h3>
        <div className={styles.formGrid}>
          <input type="text" name="name" placeholder="Ime Brenda" value={formData.name} onChange={handleChange} required className={styles.inputField} />

          <div className={styles.fullWidth}>
          </div>

          <div className={styles.formActions}>
            <button type="submit" className={styles.approveBtn}>{editingId ? "Sačuvaj Izmene" : "Dodaj"}</button>
            {editingId && (
              <button type="button" className={styles.deleteBtn} onClick={() => { setEditingId(null); setFormData({ name: '' }); }}>
                Otkaži
              </button>
            )}
          </div>
        </div>
      </form>

      <div className={styles.tableWrapper}>
        <table className={styles.table}>
          <thead>
            <tr>
              <th>Ime</th>
              <th style={{ width: '180px' }}>Akcije</th>
            </tr>
          </thead>
          <tbody>
            {brands.map(b => (
              <tr key={b.id}>
                <td>{b.name}</td>
                <td>
                  <div className={styles.actionButtons}>
                    <button className={styles.approveBtn} onClick={() => handleEdit(b)}>Izmeni</button>
                    <button className={styles.rejectBtn} onClick={() => handleDelete(b.id)}>Obriši</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default AdminBrandsPanel;
