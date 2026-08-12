import { useEffect, useState } from 'react';
import { getPendingSuggestions, approveSuggestion, rejectSuggestion } from '../services/moderatorService';
import styles from './Panel.module.css';

const SuggestionsPanel = () => {
  const [suggestions, setSuggestions] = useState([]);
  const [loading, setLoading] = useState(true);
  const [descriptionInputs, setDescriptionInputs] = useState({});

  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    try {
      const sData = await getPendingSuggestions();
      setSuggestions(sData);
    } catch (error) {
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  const handleDescriptionChange = (id, value) => {
    setDescriptionInputs(prev => ({ ...prev, [id]: value }));
  };

  const handleApprove = async (suggestion) => {
    const description = descriptionInputs[suggestion.id];
    if (!description || !description.trim()) {
      alert("Molimo vas da unesete opis za parfem pre nego što ga odobrite.");
      return;
    }

    if (!window.confirm("Da li ste sigurni da želite da ODOBRITE ovaj predlog?")) return;

    try {
      await approveSuggestion(suggestion.id, description);
      setDescriptionInputs(prev => {
        const newInputs = { ...prev };
        delete newInputs[suggestion.id];
        return newInputs;
      });
      fetchData();
    } catch (error) {
      alert(error);
    }
  };

  const handleReject = async (id) => {
    if (!window.confirm("Da li ste sigurni da želite da ODBIJETE ovaj predlog?")) return;
    try {
      await rejectSuggestion(id);
      fetchData();
    } catch (error) {
      alert(error);
    }
  };

  if (loading) return <div className={styles.loading}>Učitavanje predloga...</div>;

  return (
    <div>
      <h2 className={styles.panelTitle}>Predlozi na čekanju</h2>
      {suggestions.length === 0 ? (
        <p className={styles.emptyMessage}>Trenutno nema predloga za pregled.</p>
      ) : (
        <div className={styles.tableWrapper}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Naziv Parfema</th>
                <th>Brend</th>
                <th>Godina</th>
                <th>Note</th>
                <th>Opis za sajt</th>
                <th style={{ width: '180px' }}>Akcije</th>
              </tr>
            </thead>
            <tbody>
              {suggestions.map(s => (
                <tr key={s.id}>
                  <td>{s.perfumeName}</td>
                  <td>{s.brandName}</td>
                  <td>{s.year}</td>
                  <td>{s.notes}</td>
                  <td>
                    <textarea
                      value={descriptionInputs[s.id] || ''}
                      onChange={(e) => handleDescriptionChange(s.id, e.target.value)}
                      placeholder="Upišite opis parfema..."
                      className={styles.textarea}
                      rows="2"
                    />
                  </td>
                  <td>
                    <div className={styles.actionButtons}>
                      <button className={styles.approveBtn} onClick={() => handleApprove(s)}>Odobri</button>
                      <button className={styles.rejectBtn} onClick={() => handleReject(s.id)}>Odbij</button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
};

export default SuggestionsPanel;
