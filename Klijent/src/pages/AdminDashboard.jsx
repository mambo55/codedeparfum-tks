import { useState } from 'react';
import AdminBrandsPanel from './AdminBrandsPanel';
import AdminNotesPanel from './AdminNotesPanel';
import AdminPerfumesPanel from './AdminPerfumesPanel';
import AdminBansPanel from './AdminBansPanel';
import AdminSuggestionsPanel from './AdminSuggestionsPanel';
import styles from './AdminDashboard.module.css';

const AdminDashboard = () => {
  const [activeTab, setActiveTab] = useState('perfumes');

  return (
    <div className={`container ${styles.dashboardContainer}`}>
      <div className={styles.sidebar}>
        <h2 className={styles.sidebarTitle}>Admin Panel</h2>
        <ul className={styles.navList}>
          <li 
            className={`${styles.navItem} ${activeTab === 'perfumes' ? styles.active : ''}`}
            onClick={() => setActiveTab('perfumes')}
          >
            Parfemi
          </li>
          <li 
            className={`${styles.navItem} ${activeTab === 'brands' ? styles.active : ''}`}
            onClick={() => setActiveTab('brands')}
          >
            Brendovi
          </li>
          <li 
            className={`${styles.navItem} ${activeTab === 'notes' ? styles.active : ''}`}
            onClick={() => setActiveTab('notes')}
          >
            Note
          </li>
          <li 
            className={`${styles.navItem} ${activeTab === 'bans' ? styles.active : ''}`}
            onClick={() => setActiveTab('bans')}
          >
            Ban Zahtevi
          </li>
          <li 
            className={`${styles.navItem} ${activeTab === 'suggestions' ? styles.active : ''}`}
            onClick={() => setActiveTab('suggestions')}
          >
            Odobreni Predlozi
          </li>
        </ul>
      </div>

      <div className={styles.content}>
        {activeTab === 'perfumes' && <AdminPerfumesPanel />}
        {activeTab === 'brands' && <AdminBrandsPanel />}
        {activeTab === 'notes' && <AdminNotesPanel />}
        {activeTab === 'bans' && <AdminBansPanel />}
        {activeTab === 'suggestions' && <AdminSuggestionsPanel />}
      </div>
    </div>
  );
};

export default AdminDashboard;
