import { useState, useEffect, useRef } from 'react';
import { useAuth } from '../context/AuthContext';
import { useNavigate } from 'react-router-dom';
import { updatePerfumeStatus, getPerfumeStatus } from '../services/collectionService';
import { ChevronDown, Check, Heart, Clock, X } from 'lucide-react';
import styles from './CollectionButton.module.css';

const CollectionButton = ({ perfumeId, onStatusChange }) => {
  const { isAuthenticated } = useAuth();
  const navigate = useNavigate();
  const [status, setStatus] = useState('Ukloni');
  const [isOpen, setIsOpen] = useState(false);
  const dropdownRef = useRef(null);

  useEffect(() => {
    if (isAuthenticated) {
      setStatus(getPerfumeStatus(perfumeId));
    }
  }, [perfumeId, isAuthenticated]);

  useEffect(() => {
    const handleClickOutside = (event) => {
      if (dropdownRef.current && !dropdownRef.current.contains(event.target)) {
        setIsOpen(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  const handleStatusChange = async (newStatus) => {
    if (!isAuthenticated) {
      navigate('/login');
      return;
    }
    
    try {
      await updatePerfumeStatus(perfumeId, newStatus);
      setStatus(newStatus);
      setIsOpen(false);
      if (onStatusChange) {
        onStatusChange(perfumeId, newStatus);
      }
    } catch (error) {
      console.error("Failed to update status", error);
    }
  };

  const getStatusIcon = (currentStatus) => {
    switch(currentStatus) {
      case 'Imam': return <Check size={16} />;
      case 'Želim': return <Heart size={16} />;
      case 'Imao sam': return <Clock size={16} />;
      default: return <span className={styles.plus}>+</span>;
    }
  };

  const getStatusText = (currentStatus) => {
    if (currentStatus === 'Ukloni') return 'Dodaj u kolekciju';
    return currentStatus;
  };

  return (
    <div className={styles.dropdownContainer} ref={dropdownRef}>
      <button 
        className={`${styles.dropdownButton} ${status !== 'Ukloni' ? styles.active : ''}`}
        onClick={(e) => {
          e.preventDefault();
          e.stopPropagation();
          if (!isAuthenticated) {
            navigate('/login');
          } else {
            setIsOpen(!isOpen);
          }
        }}
      >
        <span className={styles.iconWrapper}>{getStatusIcon(status)}</span>
        <span className={styles.buttonText}>{getStatusText(status)}</span>
        {isAuthenticated && <ChevronDown size={16} className={`${styles.chevron} ${isOpen ? styles.open : ''}`} />}
      </button>

      {isOpen && isAuthenticated && (
        <div className={styles.dropdownMenu}>
          <button 
            className={`${styles.menuItem} ${status === 'Imam' ? styles.selected : ''}`}
            onClick={(e) => { e.preventDefault(); e.stopPropagation(); handleStatusChange('Imam'); }}
          >
            <Check size={16} /> Imam
          </button>
          <button 
            className={`${styles.menuItem} ${status === 'Želim' ? styles.selected : ''}`}
            onClick={(e) => { e.preventDefault(); e.stopPropagation(); handleStatusChange('Želim'); }}
          >
            <Heart size={16} /> Želim
          </button>
          <button 
            className={`${styles.menuItem} ${status === 'Imao sam' ? styles.selected : ''}`}
            onClick={(e) => { e.preventDefault(); e.stopPropagation(); handleStatusChange('Imao sam'); }}
          >
            <Clock size={16} /> Imao sam
          </button>
          
          {status !== 'Ukloni' && (
            <>
              <div className={styles.divider}></div>
              <button 
                className={`${styles.menuItem} ${styles.remove}`}
                onClick={(e) => { e.preventDefault(); e.stopPropagation(); handleStatusChange('Ukloni'); }}
              >
                <X size={16} /> Ukloni iz kolekcije
              </button>
            </>
          )}
        </div>
      )}
    </div>
  );
};

export default CollectionButton;
