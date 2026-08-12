import { Navigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const ModeratorRoute = ({ children }) => {
  const { isAuthenticated, user, loading } = useAuth();

  if (loading) {
    return <div>Učitavanje...</div>;
  }

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  if (user.role !== 'Moderator' && user.role !== 'Admin') {
    return <Navigate to="/" replace />;
  }

  return children;
};

export default ModeratorRoute;
