import React, { useState, useRef, useEffect } from 'react';
import styles from './MultiSelectDropdown.module.css';
import { Search, ChevronDown, X } from 'lucide-react';

const MultiSelectDropdown = ({ options, selectedIds, onChange, placeholder }) => {
  const [isOpen, setIsOpen] = useState(false);
  const [searchTerm, setSearchTerm] = useState('');
  const dropdownRef = useRef(null);

  useEffect(() => {
    const handleClickOutside = (event) => {
      if (dropdownRef.current && !dropdownRef.current.contains(event.target)) {
        setIsOpen(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => {
      document.removeEventListener('mousedown', handleClickOutside);
    };
  }, []);

  const filteredOptions = options.filter(opt => 
    opt.name.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const toggleOption = (id) => {
    if (selectedIds.includes(id)) {
      onChange(selectedIds.filter(selectedId => selectedId !== id));
    } else {
      onChange([...selectedIds, id]);
    }
  };

  const removeOption = (id) => {
    onChange(selectedIds.filter(selectedId => selectedId !== id));
  };

  const selectedOptions = options.filter(opt => selectedIds.includes(opt.id));

  return (
    <div className={styles.container} ref={dropdownRef}>
      <div 
        className={styles.dropdownHeader} 
        onClick={() => setIsOpen(!isOpen)}
      >
        <span>
          {selectedIds.length === 0 
            ? placeholder 
            : `Izabrano: ${selectedIds.length}`}
        </span>
        <ChevronDown size={20} className={`${styles.chevron} ${isOpen ? styles.open : ''}`} />
      </div>

      {isOpen && (
        <div className={styles.dropdownBody}>
          <div className={styles.searchWrapper}>
            <Search size={16} className={styles.searchIcon} />
            <input 
              type="text" 
              placeholder="Pretraži..." 
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className={styles.searchInput}
              autoFocus
            />
          </div>
          <div className={styles.optionsList}>
            {filteredOptions.length > 0 ? (
              filteredOptions.map(opt => (
                <label key={opt.id} className={styles.optionItem}>
                  <input 
                    type="checkbox" 
                    checked={selectedIds.includes(opt.id)}
                    onChange={() => toggleOption(opt.id)}
                    className={styles.checkbox}
                  />
                  <span className={styles.optionName}>{opt.name}</span>
                </label>
              ))
            ) : (
              <div className={styles.noResults}>Nema rezultata</div>
            )}
          </div>
        </div>
      )}

      {selectedOptions.length > 0 && (
        <div className={styles.selectedChips}>
          {selectedOptions.map(opt => (
            <div key={opt.id} className={styles.chip}>
              {opt.name}
              <button 
                className={styles.removeBtn} 
                onClick={(e) => {
                  e.stopPropagation();
                  removeOption(opt.id);
                }}
                type="button"
              >
                <X size={14} />
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default MultiSelectDropdown;
