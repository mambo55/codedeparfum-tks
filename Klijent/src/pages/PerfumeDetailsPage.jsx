import { useEffect, useState } from 'react';
import { useParams, Link } from 'react-router-dom';
import { getPerfumeById } from '../services/perfumeService';
import ReviewSection from '../components/ReviewSection';
import CollectionButton from '../components/CollectionButton';
import styles from './PerfumeDetailsPage.module.css';
import defaultImage from '../assets/default-perfume.png';

const PerfumeDetailsPage = () => {
  const { id } = useParams();
  const [perfume, setPerfume] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchPerfume = async () => {
      setLoading(true);
      try {
        const data = await getPerfumeById(id);
        setPerfume(data);
      } catch (error) {
        console.error("Greška pri dohvatanju detalja parfema:", error);
      } finally {
        setLoading(false);
      }
    };
    fetchPerfume();
  }, [id]);

  if (loading) return <div className={styles.loading}>Učitavanje detalja...</div>;
  if (!perfume) return <div className={styles.error}>Parfem nije pronađen.</div>;

  const imageUrl = perfume.imageUrl || defaultImage;

  return (
    <div className={`container ${styles.detailsContainer}`}>
      <Link to="/catalog" className={styles.backLink}>&larr; Nazad na katalog</Link>
      
      <div className={styles.contentWrapper}>
        <div className={styles.imageColumn}>
          <div className={styles.imageBox}>
            <img 
              src={imageUrl} 
              alt={perfume.name} 
              className={styles.image}
              onError={(e) => {
                e.target.onerror = null;
                e.target.src = defaultImage;
              }}
            />
          </div>
        </div>
        
        <div className={styles.infoColumn}>
          <h2 className={styles.brand}>{perfume.brandName}</h2>
          <h1 className={styles.name}>{perfume.name}</h1>
          
          <div className={styles.metaInfo}>
            <span className={styles.rating}>★ {perfume.averageRating?.toFixed(1) || '0.0'}</span>
            <span className={styles.year}>Godina: {perfume.year}</span>
          </div>
          
          <p className={styles.description}>{perfume.description}</p>
          
          <div className={styles.notesSection}>
            <h3 className={styles.notesTitle}>Mirisne note</h3>
            {perfume.notes && perfume.notes.length > 0 ? (
              <div className={styles.notesGrid}>
                {['Top', 'Middle', 'Base'].map(cat => {
                  const catNotes = perfume.notes.filter(n => n.category === cat);
                  if (catNotes.length === 0) return null;
                  return (
                    <div key={cat} className={styles.noteCategoryGroup}>
                      <span className={styles.categoryLabel}>
                        {cat === 'Top' ? 'Gornje Note' : cat === 'Middle' ? 'Srednje Note' : 'Bazne Note'}:
                      </span>
                      <div className={styles.categoryNotes}>
                        {catNotes.map((n, i) => (
                          <span key={i} className={styles.noteName}>{n.name}</span>
                        ))}
                      </div>
                    </div>
                  );
                })}
              </div>
            ) : (
              <p className={styles.noNotes}>Nema unetih nota.</p>
            )}
          </div>
          
          <div style={{ marginTop: '2rem' }}>
            <CollectionButton perfumeId={perfume.id} />
          </div>
        </div>
      </div>

      <ReviewSection perfumeId={perfume.id} />
    </div>
  );
};

export default PerfumeDetailsPage;
