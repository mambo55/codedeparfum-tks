import { useEffect, useState } from 'react';
import { getPerfumes, getBrands, getNotes } from '../services/perfumeService';
import PerfumeCard from '../components/PerfumeCard';
import styles from './CatalogPage.module.css';

const CatalogPage = () => {
  const [perfumes, setPerfumes] = useState([]);
  const [brands, setBrands] = useState([]);
  const [notes, setNotes] = useState([]);
  const [loading, setLoading] = useState(false);

  const [searchTerm, setSearchTerm] = useState('');
  const [selectedBrand, setSelectedBrand] = useState('');
  const [selectedNotes, setSelectedNotes] = useState([]);
  const [sortByRatingDesc, setSortByRatingDesc] = useState(false);
  const [pageNumber, setPageNumber] = useState(1);
  const pageSize = 8;
  const [hasMore, setHasMore] = useState(true);

  useEffect(() => {
    const loadFilters = async () => {
      try {
        const [brandsData, notesData] = await Promise.all([getBrands(), getNotes()]);
        setBrands(brandsData);
        setNotes(notesData);
      } catch (err) {
        console.error("Greška pri učitavanju filtera:", err);
      }
    };
    loadFilters();
  }, []);

  const fetchPerfumes = async (pageNum, reset = false) => {
    setLoading(true);
    try {
      const params = {
        searchTerm: searchTerm || undefined,
        brandName: selectedBrand || undefined,
        noteName: selectedNotes.length > 0 ? selectedNotes[0] : undefined,
        sortByRatingDesc: sortByRatingDesc,
        pageNumber: pageNum,
        pageSize
      };

      let data = await getPerfumes(params);

      if (selectedNotes.length > 1) {
        data = data.filter(p =>
          selectedNotes.every(noteName =>
            p.notes?.some(n => n.name.toLowerCase() === noteName.toLowerCase())
          )
        );
      }

      setHasMore(data.length >= pageSize);

      if (reset) {
        setPerfumes(data);
      } else {
        setPerfumes(prev => [...prev, ...data]);
      }
    } catch (error) {
      console.error("Greška pri dohvatanju kataloga:", error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    setPageNumber(1);
    fetchPerfumes(1, true);
  }, [searchTerm, selectedBrand, selectedNotes, sortByRatingDesc]);

  const handleNoteToggle = (noteName) => {
    setSelectedNotes(prev =>
      prev.includes(noteName)
        ? prev.filter(n => n !== noteName)
        : [...prev, noteName]
    );
  };

  const clearFilters = () => {
    setSelectedBrand('');
    setSelectedNotes([]);
    setSearchTerm('');
    setSortByRatingDesc(false);
  };

  const loadMore = () => {
    const nextPage = pageNumber + 1;
    setPageNumber(nextPage);
    fetchPerfumes(nextPage, false);
  };

  return (
    <div className={`container ${styles.catalogContainer}`}>

      <div className={styles.header}>
        <h1 className={styles.title}>Katalog Parfema</h1>
        <input
          type="text"
          placeholder="Pretraži po imenu parfema..."
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          className={styles.searchBar}
        />
      </div>

      <div className={styles.mainLayout}>
        <aside className={styles.sidebar}>

          <div className={styles.filterSection}>
            <h3 className={styles.filterTitle}>Sortiranje</h3>
            <label className={styles.noteLabel}>
              <input
                type="checkbox"
                checked={sortByRatingDesc}
                onChange={(e) => setSortByRatingDesc(e.target.checked)}
                className={styles.noteCheckbox}
              />
              <span>Najbolje ocenjeni</span>
            </label>
          </div>

          <div className={styles.filterSection}>
            <h3 className={styles.filterTitle}>Brend</h3>
            <select
              value={selectedBrand}
              onChange={(e) => setSelectedBrand(e.target.value)}
              className={styles.brandSelect}
            >
              <option value="">Svi brendovi</option>
              {brands.map(brand => (
                <option key={brand.id} value={brand.name}>{brand.name}</option>
              ))}
            </select>
          </div>

          <div className={styles.filterSection}>
            <h3 className={styles.filterTitle}>Mirisne Note</h3>
            <div className={styles.notesList}>
              {notes.map(note => (
                <label key={note.id} className={styles.noteLabel}>
                  <input
                    type="checkbox"
                    checked={selectedNotes.includes(note.name)}
                    onChange={() => handleNoteToggle(note.name)}
                    className={styles.noteCheckbox}
                  />
                  <span>{note.name}</span>
                </label>
              ))}
            </div>
          </div>

          {(selectedBrand || selectedNotes.length > 0 || searchTerm || sortByRatingDesc) && (
            <button onClick={clearFilters} className={styles.clearButton}>
              ✕ Obriši filtere
            </button>
          )}
        </aside>

        <div className={styles.content}>
          <div className={styles.grid}>
            {perfumes.map(perfume => (
              <PerfumeCard key={perfume.id} perfume={perfume} />
            ))}
          </div>

          {loading && <div className={styles.loading}>Učitavanje...</div>}

          {!loading && hasMore && perfumes.length > 0 && (
            <div className={styles.loadMoreContainer}>
              <button onClick={loadMore} className={styles.loadMoreButton}>
                Učitaj još
              </button>
            </div>
          )}

          {!loading && perfumes.length === 0 && (
            <div className={styles.noResults}>
              Nema parfema koji odgovaraju vašoj pretrazi.
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default CatalogPage;
