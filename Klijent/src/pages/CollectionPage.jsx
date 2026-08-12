import { useState, useEffect } from 'react';
import { useAuth } from '../context/AuthContext';
import { Navigate } from 'react-router-dom';
import { getUserCollection } from '../services/collectionService';
import PerfumeCard from '../components/PerfumeCard';
import { Check, Heart, Clock } from 'lucide-react';
import styles from './CollectionPage.module.css';

const CollectionPage = () => {
  const { user } = useAuth();
  const [collection, setCollection] = useState([]);
  const [loading, setLoading] = useState(true);
  const [activeTab, setActiveTab] = useState('Imam');

  useEffect(() => {
    const fetchCollection = async () => {
      setLoading(true);
      const data = await getUserCollection();
      setCollection(data);
      setLoading(false);
    };

    if (user) {
      fetchCollection();
    }
  }, [user]);

  if (!user) {
    return <Navigate to="/login" />;
  }

  const filteredCollection = collection.filter(item => item.status === activeTab);

  const handleCollectionChange = (perfumeId, newStatus) => {
    if (newStatus === 'Ukloni') {
      setCollection(prev => prev.filter(item => item.perfumeId !== perfumeId));
    } else {
      setCollection(prev => {
        const exists = prev.find(item => item.perfumeId === perfumeId);
        if (exists) {
          return prev.map(item => item.perfumeId === perfumeId ? { ...item, status: newStatus } : item);
        } else {
          return prev;
        }
      });
    }
  };

  return (
    <div className={`container ${styles.collectionContainer}`}>
      <div className={styles.header}>
        <h1 className={styles.title}>Moja Kolekcija</h1>
        <p className={styles.subtitle}>Pregled svih parfema koje pratite.</p>
      </div>

      <div className={styles.tabs}>
        <button 
          className={`${styles.tab} ${activeTab === 'Imam' ? styles.activeTab : ''}`}
          onClick={() => setActiveTab('Imam')}
        >
          <Check size={18} /> Imam
          <span className={styles.count}>
            {collection.filter(i => i.status === 'Imam').length}
          </span>
        </button>
        <button 
          className={`${styles.tab} ${activeTab === 'Želim' ? styles.activeTab : ''}`}
          onClick={() => setActiveTab('Želim')}
        >
          <Heart size={18} /> Želim
          <span className={styles.count}>
            {collection.filter(i => i.status === 'Želim').length}
          </span>
        </button>
        <button 
          className={`${styles.tab} ${activeTab === 'Imao sam' ? styles.activeTab : ''}`}
          onClick={() => setActiveTab('Imao sam')}
        >
          <Clock size={18} /> Imao sam
          <span className={styles.count}>
            {collection.filter(i => i.status === 'Imao sam').length}
          </span>
        </button>
      </div>

      <div className={styles.content}>
        {loading ? (
          <div className={styles.loading}>Učitavanje kolekcije...</div>
        ) : filteredCollection.length > 0 ? (
          <div className={styles.grid}>
            {filteredCollection.map(item => (
              <PerfumeCard key={item.perfumeId} perfume={item.perfume} onCollectionChange={handleCollectionChange} />
            ))}
          </div>
        ) : (
          <div className={styles.emptyState}>
            <p>Trenutno nemate parfema u ovoj kategoriji.</p>
          </div>
        )}
      </div>
    </div>
  );
};

export default CollectionPage;
