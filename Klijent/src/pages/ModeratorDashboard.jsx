import { useState } from 'react';
import SuggestionsPanel from './SuggestionsPanel';
import ReportsPanel from './ReportsPanel';
import styles from './ModeratorDashboard.module.css';

const ModeratorDashboard = () => {
  const [activeTab, setActiveTab] = useState('suggestions');

  return (
    <div className={`container ${styles.dashboardContainer}`}>
      <div className={styles.header}>
        <h1 className={styles.title}>Moderatorski Panel</h1>
        <p className={styles.subtitle}>Upravljanje predlozima parfema i prijavljenim recenzijama.</p>
      </div>

      <div className={styles.tabs}>
        <button 
          className={`${styles.tab} ${activeTab === 'suggestions' ? styles.activeTab : ''}`}
          onClick={() => setActiveTab('suggestions')}
        >
          Predlozi Parfema
        </button>
        <button 
          className={`${styles.tab} ${activeTab === 'reports' ? styles.activeTab : ''}`}
          onClick={() => setActiveTab('reports')}
        >
          Prijavljene Recenzije
        </button>
      </div>

      <div className={styles.content}>
        {activeTab === 'suggestions' ? <SuggestionsPanel /> : <ReportsPanel />}
      </div>
    </div>
  );
};

export default ModeratorDashboard;
