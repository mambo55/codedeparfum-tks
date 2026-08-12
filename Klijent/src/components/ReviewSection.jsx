import { useState, useEffect } from 'react';
import { useAuth } from '../context/AuthContext';
import { getReviewsForPerfume, addReview, reportReview, deleteReview } from '../services/reviewService';
import CustomDialog from './CustomDialog';
import styles from './ReviewSection.module.css';

const ReviewSection = ({ perfumeId }) => {
  const { user } = useAuth();
  const [reviews, setReviews] = useState([]);
  const [loading, setLoading] = useState(true);

  const [rating, setRating] = useState(5);
  const [comment, setComment] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [message, setMessage] = useState(null);

  useEffect(() => {
    const fetchReviews = async () => {
      setLoading(true);
      const data = await getReviewsForPerfume(perfumeId);
      setReviews(data);
      setLoading(false);
    };
    fetchReviews();
  }, [perfumeId]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!comment.trim() || submitting) return;

    setSubmitting(true);
    try {
      await addReview({
        perfumeId,
        rating: Number(rating),
        comment
      });

      const updated = await getReviewsForPerfume(perfumeId);
      setReviews(updated);

      setComment('');
      setRating(5);
      setMessage({ type: 'success', text: 'Recenzija uspešno dodata!' });
      setTimeout(() => setMessage(null), 3000);
    } catch (error) {
      setMessage({ type: 'error', text: 'Greška pri dodavanju recenzije.' });
    } finally {
      setSubmitting(false);
    }
  };

  const [dialogConfig, setDialogConfig] = useState({ isOpen: false });

  const handleReport = (reviewId) => {
    if (!user) {
      setDialogConfig({
        isOpen: true,
        title: "Prijava potrebna",
        message: "Morate biti prijavljeni da biste prijavili recenziju.",
        hideCancel: true,
        confirmText: "U redu"
      });
      return;
    }
    setDialogConfig({
      isOpen: true,
      title: "Prijavi recenziju",
      message: "Navedite razlog prijave ove recenzije moderatorima:",
      isPrompt: true,
      defaultValue: "Neprimeren sadržaj / Govor mržnje",
      confirmText: "Prijavi",
      onConfirm: async (reason) => {
        setDialogConfig({ isOpen: false });
        if (!reason || !reason.trim()) return;
        try {
          const res = await reportReview(reviewId, reason.trim());
          setDialogConfig({
            isOpen: true,
            title: "Uspešno",
            message: res.message || "Recenzija je uspešno prijavljena moderatorima.",
            hideCancel: true,
            confirmText: "U redu"
          });
        } catch (error) {
          setDialogConfig({
            isOpen: true,
            title: "Greška",
            message: "Došlo je do greške prilikom prijave.",
            hideCancel: true,
            confirmText: "U redu"
          });
        }
      }
    });
  };

  const handleDelete = (reviewId) => {
    if (!user) return;
    setDialogConfig({
      isOpen: true,
      title: "Obriši recenziju",
      message: "Da li ste sigurni da želite trajno da obrišete ovu recenziju?",
      isPrompt: false,
      confirmText: "Obriši",
      onConfirm: async () => {
        setDialogConfig({ isOpen: false });
        try {
          await deleteReview(reviewId);
          const updated = await getReviewsForPerfume(perfumeId);
          setReviews(updated);
          setDialogConfig({
            isOpen: true,
            title: "Obrisano",
            message: "Recenzija je uspešno obrisana.",
            hideCancel: true,
            confirmText: "U redu"
          });
        } catch (error) {
          setDialogConfig({
            isOpen: true,
            title: "Greška",
            message: error.response?.data?.message || "Greška pri brisanju recenzije.",
            hideCancel: true,
            confirmText: "U redu"
          });
        }
      }
    });
  };

  const isAdminOrMod = user && (user.role === 'Admin' || user.role === 'Moderator' || (Array.isArray(user.role) && (user.role.includes('Admin') || user.role.includes('Moderator'))));

  return (
    <div className={styles.reviewSection}>
      <h3 className={styles.title}>Recenzije</h3>

      {user ? (
        <form onSubmit={handleSubmit} className={styles.form}>
          <h4 className={styles.formTitle}>Ostavi svoju recenziju</h4>
          {message && (
            <div className={message.type === 'success' ? styles.successMsg : styles.errorMsg}>
              {message.text}
            </div>
          )}
          <div className={styles.formGroup}>
            <label>Ocena:</label>
            <select value={rating} onChange={(e) => setRating(e.target.value)} className={styles.select}>
              <option value="5">5 - Odličan</option>
              <option value="4">4 - Vrlo dobar</option>
              <option value="3">3 - Dobar</option>
              <option value="2">2 - Dovoljan</option>
              <option value="1">1 - Loš</option>
            </select>
          </div>
          <div className={styles.formGroup}>
            <label>Komentar:</label>
            <textarea
              rows="4"
              value={comment}
              onChange={(e) => setComment(e.target.value)}
              className={styles.textarea}
              placeholder="Napiši svoje utiske..."
              required
            ></textarea>
          </div>
          <button type="submit" disabled={submitting} className={styles.submitBtn}>
            {submitting ? 'Slanje...' : 'Pošalji recenziju'}
          </button>
        </form>
      ) : (
        <p className={styles.loginPrompt}>
          Morate biti prijavljeni da biste ostavili recenziju.
        </p>
      )}

      <div className={styles.reviewList}>
        {loading ? (
          <p>Učitavanje recenzija...</p>
        ) : reviews.length > 0 ? (
          reviews.map((rev) => {
            const isOwner = user && user.id === rev.userId;
            const canDelete = isAdminOrMod || isOwner;

            return (
              <div key={rev.id} className={styles.reviewCard}>
                <div className={styles.reviewHeader}>
                  <div>
                    <span className={styles.username}>{rev.userName}</span>
                    <span className={styles.rating}> {'★'.repeat(rev.rating)}{'☆'.repeat(5 - rev.rating)}</span>
                  </div>
                  {user && (
                    canDelete ? (
                      <button onClick={() => handleDelete(rev.id)} className={styles.reportBtn} style={{backgroundColor: '#8b0000', borderColor: '#ff4d4d'}} title="Obriši recenziju">
                        Obriši
                      </button>
                    ) : !rev.isStaff ? (
                      <button onClick={() => handleReport(rev.id)} className={styles.reportBtn} title="Prijavi recenziju">
                        Prijavi
                      </button>
                    ) : null
                  )}
                </div>
                <p className={styles.comment}>{rev.comment}</p>
                <small className={styles.date}>
                  {new Date(rev.createdAt).toLocaleDateString()}
                </small>
              </div>
            );
          })
        ) : (
          <p className={styles.noReviews}>Još uvek nema recenzija za ovaj parfem.</p>
        )}
      </div>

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

export default ReviewSection;
