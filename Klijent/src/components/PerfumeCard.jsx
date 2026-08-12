import { Link } from 'react-router-dom';
import CollectionButton from './CollectionButton';
import styles from './PerfumeCard.module.css';
import defaultImage from '../assets/default-perfume.png';

const PerfumeCard = ({ perfume, onCollectionChange }) => {
  const imageUrl = perfume.imageUrl || defaultImage;

  return (
    <div className={styles.card}>
      <div className={styles.imageContainer}>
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
      <div className={styles.content}>
        <h3 className={styles.brand}>{perfume.brandName}</h3>
        <h4 className={styles.name}>{perfume.name}</h4>
        
        <div className={styles.details}>
          <span className={styles.rating}>★ {perfume.averageRating?.toFixed(1) || '0.0'}</span>
          <span className={styles.year}>{perfume.year}</span>
        </div>

        <CollectionButton perfumeId={perfume.id} onStatusChange={onCollectionChange} />

        <Link to={`/perfume/${perfume.id}`} className={styles.button}>
          Detaljnije
        </Link>
      </div>
    </div>
  );
};

export default PerfumeCard;
