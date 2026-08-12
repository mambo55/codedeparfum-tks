import { useEffect, useState } from 'react';
import { getPendingReports, resolveReport } from '../services/moderatorService';
import CustomDialog from '../components/CustomDialog';
import styles from './Panel.module.css';

const ReportsPanel = () => {
  const [reports, setReports] = useState([]);
  const [loading, setLoading] = useState(true);
  const [dialogConfig, setDialogConfig] = useState({ isOpen: false });

  useEffect(() => {
    fetchReports();
  }, []);

  const fetchReports = async () => {
    try {
      const data = await getPendingReports();
      setReports(data);
    } catch (error) {
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  const handleResolve = (id, action, report) => {
    if (action === 'DeleteReview') {
      setDialogConfig({
        isOpen: true,
        title: "Obriši recenziju",
        message: "Da li ste sigurni da želite samo da obrišete ovu recenziju?",
        isPrompt: false,
        confirmText: "Obriši",
        onConfirm: async () => {
          setDialogConfig({ isOpen: false });
          try {
            await resolveReport(id, action);
            fetchReports();
            setDialogConfig({
              isOpen: true,
              title: "Uspešno",
              message: "Recenzija je obrisana.",
              hideCancel: true,
              confirmText: "U redu"
            });
          } catch (error) {
            setDialogConfig({
              isOpen: true,
              title: "Greška",
              message: typeof error === 'string' ? error : (error.message || "Greška pri brisanju."),
              hideCancel: true,
              confirmText: "U redu"
            });
          }
        }
      });
    } else {
      setDialogConfig({
        isOpen: true,
        title: "Obriši + Zatraži Ban",
        message: "Unesite detaljan razlog za BAN koji će videti Admin:",
        isPrompt: true,
        defaultValue: `Prekršaj pravila (Komentar: "${report?.reviewComment}")`,
        confirmText: "Zatraži Ban",
        onConfirm: async (customReason) => {
          setDialogConfig({ isOpen: false });
          if (!customReason || !customReason.trim()) return;
          try {
            await resolveReport(id, action, customReason.trim());
            fetchReports();
            setDialogConfig({
              isOpen: true,
              title: "Zahtev poslat",
              message: "Recenzija je obrisana i zahtev za ban je prosleđen administratoru.",
              hideCancel: true,
              confirmText: "U redu"
            });
          } catch (error) {
            setDialogConfig({
              isOpen: true,
              title: "Greška",
              message: typeof error === 'string' ? error : (error.message || "Greška."),
              hideCancel: true,
              confirmText: "U redu"
            });
          }
        }
      });
    }
  };

  if (loading) return <div className={styles.loading}>Učitavanje prijava...</div>;

  return (
    <div>
      <h2 className={styles.panelTitle}>Prijavljene Recenzije</h2>
      {reports.length === 0 ? (
        <p className={styles.emptyMessage}>Trenutno nema prijava za pregled.</p>
      ) : (
        <div className={styles.tableWrapper}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Razlog Prijave</th>
                <th>Sadržaj Recenzije</th>
                <th style={{ width: '180px' }}>Akcije</th>
              </tr>
            </thead>
            <tbody>
              {reports.map(r => (
                <tr key={r.id}>
                  <td><strong>{r.reason}</strong></td>
                  <td>"{r.reviewComment}"</td>
                  <td>
                    <div className={styles.actionButtonsCol}>
                      <button
                        className={styles.deleteBtn}
                        onClick={() => handleResolve(r.id, 'DeleteReview', r)}
                      >
                        Samo obriši recenziju
                      </button>
                      <button
                        className={styles.banBtn}
                        onClick={() => handleResolve(r.id, 'RequestBan', r)}
                      >
                        Obriši + Zatraži Ban
                      </button>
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

export default ReportsPanel;
