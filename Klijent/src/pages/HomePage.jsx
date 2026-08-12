import { useEffect, useState, useRef } from 'react';
import { Link } from 'react-router-dom';
import { getPerfumes } from '../services/perfumeService';
import PerfumeCard from '../components/PerfumeCard';
import { ChevronLeft, ChevronRight } from 'lucide-react';
import styles from './HomePage.module.css';

const HomePage = () => {
  const [featuredPerfumes, setFeaturedPerfumes] = useState([]);
  const [loading, setLoading] = useState(true);
  const carouselRef = useRef(null);

  useEffect(() => {
    const fetchFeatured = async () => {
      try {
        const data = await getPerfumes({ pageNumber: 1, pageSize: 10 });
        setFeaturedPerfumes(data);
      } catch (error) {
        console.error("Greška pri dohvatanju parfema:", error);
      } finally {
        setLoading(false);
      }
    };

    fetchFeatured();
  }, []);

  const scrollLeft = () => {
    if (carouselRef.current) {
      carouselRef.current.scrollBy({ left: -320, behavior: 'smooth' });
    }
  };

  const scrollRight = () => {
    if (carouselRef.current) {
      carouselRef.current.scrollBy({ left: 320, behavior: 'smooth' });
    }
  };

  return (
    <div className={styles.homeContainer}>
      <section className={styles.hero}>
        <div className={styles.heroContent}>
          <h1 className={styles.title}>
            Otkrijte Vaš <span className={styles.gold}>Signature</span> Miris
          </h1>
          <p className={styles.subtitle}>
            Ekskluzivna kolekcija najluksuznijih parfema na jednom mestu.
          </p>
          <Link to="/catalog" className={styles.ctaButton}>
            Istraži Katalog
          </Link>
        </div>
      </section>

      <section className={`container ${styles.featuredSection}`}>
        <h2 className={styles.sectionTitle}>Istaknuti Parfemi</h2>
        {loading ? (
          <div className={styles.loading}>Učitavanje...</div>
        ) : (
          <div className={styles.carouselContainer}>
            <button className={`${styles.navButton} ${styles.navLeft}`} onClick={scrollLeft}>
              <ChevronLeft size={28} />
            </button>
            <div className={styles.carouselTrack} ref={carouselRef}>
              {featuredPerfumes.map(perfume => (
                <div key={perfume.id} className={styles.carouselItem}>
                  <PerfumeCard perfume={perfume} />
                </div>
              ))}
            </div>
            <button className={`${styles.navButton} ${styles.navRight}`} onClick={scrollRight}>
              <ChevronRight size={28} />
            </button>
          </div>
        )}
      </section>
    </div>
  );
};

export default HomePage;
