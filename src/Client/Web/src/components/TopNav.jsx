import { Link, useLocation, useNavigate } from 'react-router-dom';
import { useContext } from 'react';
import AuthContext from '../AuthContext.jsx';

export function TopNav() {
  const location = useLocation();
  const navigate = useNavigate();
  const auth = useContext(AuthContext);
  const active = (path) => (location.pathname === path ? 'nav-link nav-link--active' : 'nav-link');

  const handleSignOut = () => {
    auth.logout();
    navigate('/login');
  };

  return (
    <nav className="top-nav">
      <div className="nav-brand">
        <Link to="/" className="nav-logo">SyncVault</Link>
      </div>
      <div className="nav-links">
        <Link to="/dashboard" className={active('/dashboard')}>Dashboard</Link>
        <Link to="/folders" className={active('/folders')}>Folders</Link>
        <Link to="/activity" className={active('/activity')}>Activity</Link>
        <Link to="/devices" className={active('/devices')}>Devices</Link>
      </div>
      <div className="nav-actions">
        {auth?.isAuthenticated ? (
          <button className="button button-secondary" onClick={handleSignOut}>Sign out</button>
        ) : (
          <Link to="/login" className="button button-primary">Sign in</Link>
        )}
      </div>
    </nav>
  );
}
