import { useEffect, useState } from 'react';
import { getBanRequests, resolveBanRequest } from '../services/adminService';
import CustomDialog from '../components/CustomDialog';
import styles from './Panel.module.css';

const AdminBansPanel = () => {
  const [requests, setRequests] = useState([]);
  const [loading, setLoading] = useState(true);
  const [durations, setDurations] = useState({});
  const [dialogConfig, setDialogConfig] = useState({ isOpen: false });

  const handleDurationChange = (id, val) => {
    setDurations(prev => ({ ...prev, [id]: val }));
  };

  const fetchRequests = async () => {
    setLoading(true);
    try {
      const data = await getBanRequests();
      setRequests(data);
    } catch (error) {
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchRequests();
  }, []);

  const handleResolve = (id, isApprove) => {
    const duration = isApprove ? (durations[id] || 'Permanent') : 'Reject';
    let durationText = "";
    if (duration === "1Day") durationText = "1 Dan";
    else if (duration === "1Week") durationText = "1 Nedelja";
    else if (duration === "1Month") durationText = "1 Mesec";
    else if (duration === "Permanent") durationText = "trajno";

    const actionText = isApprove ? `BANUJETE korisnika na period: ${durationText}` : "ODBACITE ovaj zahtev za ban";
    
    setDialogConfig({
      isOpen: true,
      title: isApprove ? "Potvrda Sankcije (BAN)" : "Odbacivanje Zahteva",
      message: `Da li ste sigurni da želite da ${actionText}?`,
      isPrompt: false,
      confirmText: isApprove ? "Potvrdi Ban" : "Odbaci Zahtev",
      onConfirm: async () => {
        setDialogConfig({ isOpen: false });
        try {
          await resolveBanRequest(id, duration);
          fetchRequests();
          setDialogConfig({
            isOpen: true,
            title: "Uspešno",
            message: isApprove ? "Korisnik je uspešno banovan." : "Zahtev je odbačen.",
            hideCancel: true,
            confirmText: "U redu"
          });
        } catch (error) {
          setDialogConfig({
            isOpen: true,
            title: "Greška",
            message: typeof error === 'string' ? error : (error.message || "Greška pri obradi."),
            hideCancel: true,
            confirmText: "U redu"
          });
        }
      }
    });
  };

  if (loading && requests.length === 0) return <div className={styles.loading}>Učitavanje...</div>;

  return (
    <div>
      <h2 className={styles.panelTitle}>Zahtevi za Banovanje Korisnika</h2>

      {requests.length === 0 ? (
        <p className={styles.emptyMessage}>Trenutno nema zahteva za banovanje.</p>
      ) : (
        <div className={styles.tableWrapper}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Korisnik</th>
                <th>Zahtevao Moderator</th>
                <th>Razlog</th>
                <th style={{ width: '180px' }}>Akcije</th>
              </tr>
            </thead>
            <tbody>
              {requests.map(r => (
                <tr key={r.id}>
                  <td><strong>{r.userEmail}</strong></td>
                  <td>{r.moderatorEmail}</td>
                  <td>"{r.reason}"</td>
                  <td>
                    <div className={styles.actionButtons} style={{ display: 'flex', gap: '10px', alignItems: 'center' }}>
                      <select 
                        className={styles.selectField}
                        style={{ width: '130px', padding: '8px' }}
                        value={durations[r.id] || 'Permanent'}
                        onChange={(e) => handleDurationChange(r.id, e.target.value)}
                      >
                        <option value="1Day">1 Dan</option>
                        <option value="1Week">1 Nedelja</option>
                        <option value="1Month">1 Mesec</option>
                        <option value="Permanent">Trajno</option>
                      </select>
                      <button className={styles.rejectBtn} onClick={() => handleResolve(r.id, true)}>Potvrdi BAN</button>
                      <button className={styles.deleteBtn} onClick={() => handleResolve(r.id, false)}>Odbaci Zahtev</button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      <CustomDialog
        isOpen={dialogConfig.isOpen}
        title={dialogConfig.title}
        message={dialogConfig.message}
        isPrompt={dialogConfig.isPrompt}
        defaultValue={dialogConfig.defaultValue}
        confirmText={dialogConfig.confirmText}
        onConfirm={dialogConfig.onConfirm}
        onClose={() => setDialogConfig({ isOpen: false })}
      />
    </div>
  );
};

export default AdminBansPanel;
