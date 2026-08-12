import { useState } from 'react';
import { useAuth } from '../context/AuthContext';
import { suggestPerfume } from '../services/suggestionService';
import styles from './SuggestPerfumePage.module.css';
import { Navigate } from 'react-router-dom';

const SuggestPerfumePage = () => {
  const { user } = useAuth();
  const [formData, setFormData] = useState({
    perfumeName: '',
    brandName: '',
    notes: '',
    year: ''
  });
  const [submitting, setSubmitting] = useState(false);
  const [message, setMessage] = useState(null);

  if (!user) {
    return <Navigate to="/login" />;
  }

  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setSubmitting(true);
    setMessage(null);

    try {
      const dataToSend = {
        ...formData,
        year: parseInt(formData.year) || 0
      };
      const result = await suggestPerfume(dataToSend);
      setMessage({ type: 'success', text: result.message || 'Predlog uspešno poslat!' });
      setFormData({ perfumeName: '', brandName: '', notes: '', year: '' });
    } catch (error) {
      const errorMessage = error.response?.data?.title || error.message || error || 'Došlo je do greške prilikom slanja predloga.';
      setMessage({ type: 'error', text: `Greška: ${errorMessage}` });
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className={`container ${styles.suggestContainer}`}>
      <div className={styles.formCard}>
        <h1 className={styles.title}>Predloži Novi Parfem</h1>
        <p className={styles.subtitle}>
          Ne možete da pronađete svoj omiljeni parfem? Pošaljite nam predlog i naši moderatori će ga dodati u katalog.
        </p>

        {message && (
          <div className={message.type === 'success' ? styles.successMsg : styles.errorMsg}>
            {message.text}
          </div>
        )}

        <form onSubmit={handleSubmit} className={styles.form}>
          <div className={styles.formGroup}>
            <label htmlFor="brandName">Naziv brenda</label>
            <input
              type="text"
              id="brandName"
              name="brandName"
              value={formData.brandName}
              onChange={handleChange}
              className={styles.input}
              placeholder="Tom Ford"
              required
            />
          </div>

          <div className={styles.formGroup}>
            <label htmlFor="perfumeName">Naziv parfema</label>
            <input
              type="text"
              id="perfumeName"
              name="perfumeName"
              value={formData.perfumeName}
              onChange={handleChange}
              className={styles.input}
              placeholder="Tobacco Vanille"
              required
            />
          </div>

          <div className={styles.formGroup}>
            <label htmlFor="year">Godina proizvodnje</label>
            <input
              type="number"
              id="year"
              name="year"
              value={formData.year}
              onChange={handleChange}
              className={styles.input}
              placeholder="2007"
              min="1800"
              max={new Date().getFullYear()}
              required
            />
          </div>

          <div className={styles.formGroup}>
            <label htmlFor="notes">Glavne note</label>
            <input
              type="text"
              id="notes"
              name="notes"
              value={formData.notes}
              onChange={handleChange}
              className={styles.input}
              placeholder="Vanila, Duvan, Kakao"
              required
            />
          </div>

          <button type="submit" disabled={submitting} className={styles.submitBtn}>
            {submitting ? 'Slanje...' : 'Pošalji predlog'}
          </button>
        </form>
      </div>
    </div>
  );
};

export default SuggestPerfumePage;
