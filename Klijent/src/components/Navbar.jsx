import { Link, useNavigate } from 'react-router-dom';
import { User, Search, ShoppingBag, LogOut } from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import styles from './Navbar.module.css';

const Navbar = () => {
  const { isAuthenticated, logout, user } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/');
  };

  return (
    <nav className={styles.navbar}>
      <div className={`container ${styles.navContainer}`}>
        <Link to="/" className={styles.logo}>
          CODE DE <span className={styles.gold}>PARFUM</span>
        </Link>

        <div className={styles.navLinks}>
          <Link to="/">Početna</Link>
          <Link to="/catalog">Katalog</Link>
          {isAuthenticated && <Link to="/suggest">Predloži parfem</Link>}
          {isAuthenticated && (user.role === 'Moderator' || user.role === 'Admin') && (
            <Link to="/moderator" className={styles.gold}>Moderator</Link>
          )}
          {isAuthenticated && user.role === 'Admin' && (
            <Link to="/admin" className={styles.gold}>Admin</Link>
          )}
        </div>

        <div className={styles.navIcons}>

          {isAuthenticated ? (
            <>
              <span className={styles.greeting} title={user?.email}>
                Zdravo, {user?.displayName || user?.email?.split('@')[0]}
              </span>
              <Link to="/collection">
                <ShoppingBag size={20} className={styles.icon} title="Moja Kolekcija" />
              </Link>
              <button onClick={handleLogout} className={styles.iconBtn} title="Odjavi se">
                <LogOut size={20} />
              </button>
            </>
          ) : (

            <Link to="/login" style={{ color: 'inherit' }}>
              <User size={20} className={styles.icon} title="Prijavi se" />
            </Link>
          )}
        </div>
      </div>
    </nav>
  );
};

export default Navbar;