import { Navigate } from 'react-router-dom';
import { authService } from '../../services/auth.service';

const PrivateRoute = ({ children, requireAdmin = false }) => {
  const token = localStorage.getItem('token');
  const user = authService.getCurrentUser();
  
  if (!token) {
    return <Navigate to="/login" />;
  }
  
  if (requireAdmin && !authService.isAdmin()) {
    return <Navigate to="/" />;
  }
  
  return children;
};

export default PrivateRoute;