import { useEffect, useState } from 'react';
import { getAllNotes, createNote, updateNote, deleteNote } from '../services/adminService';
import styles from './Panel.module.css';

const AdminNotesPanel = () => {
  const [notes, setNotes] = useState([]);
  const [loading, setLoading] = useState(true);

  const [formData, setFormData] = useState({ name: '' });
  const [editingId, setEditingId] = useState(null);

  const fetchNotes = async () => {
    setLoading(true);
    try {
      const data = await getAllNotes();
      setNotes(data);
    } catch (error) {
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchNotes();
  }, []);

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.type === 'number' ? parseInt(e.target.value) : e.target.value });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editingId) {
        await updateNote(editingId, { id: editingId, ...formData });
      } else {
        await createNote(formData);
      }
      setFormData({ name: '' });
      setEditingId(null);
      fetchNotes();
    } catch (error) {
      alert(error);
    }
  };

  const handleEdit = (note) => {
    setEditingId(note.id);
    setFormData({ name: note.name });
  };

  const handleDelete = async (id) => {
    if (!window.confirm("Da li ste sigurni da želite da obrišete ovu notu?")) return;
    try {
      await deleteNote(id);
      fetchNotes();
    } catch (error) {
      alert(error);
    }
  };

  if (loading && notes.length === 0) return <div className={styles.loading}>Učitavanje...</div>;

  return (
    <div>
      <h2 className={styles.panelTitle}>Upravljanje Notama</h2>

      <form onSubmit={handleSubmit} className={styles.adminForm}>
        <h3>{editingId ? "Izmeni Notu" : "Dodaj Novu Notu"}</h3>
        <div className={styles.formGrid}>
          <input type="text" name="name" placeholder="Ime Note" value={formData.name} onChange={handleChange} required className={styles.inputField} />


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
            {notes.map(n => (
              <tr key={n.id}>
                <td>{n.name}</td>
                <td>
                  <div className={styles.actionButtons}>
                    <button className={styles.approveBtn} onClick={() => handleEdit(n)}>Izmeni</button>
                    <button className={styles.rejectBtn} onClick={() => handleDelete(n.id)}>Obriši</button>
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

export default AdminNotesPanel;
