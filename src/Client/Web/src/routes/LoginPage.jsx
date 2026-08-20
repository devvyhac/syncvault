import { useContext, useState } from 'react';
import { motion } from 'framer-motion';
import { Link, useNavigate } from 'react-router-dom';
import { FiMail, FiLock } from 'react-icons/fi';
import AuthContext from '../AuthContext.jsx';
import { getDeviceId, login } from '../api.js';

export function LoginPage() {
  const navigate = useNavigate();
  const auth = useContext(AuthContext);
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [message, setMessage] = useState('');

  const handleLogin = async (event) => {
    event.preventDefault();
    setMessage('Logging in...');
    try {
      const data = await login(email, password, getDeviceId());
      setMessage('Logged in successfully!');
      auth.login({
        email,
        userId: data.userId,
        accessToken: data.accessToken,
        refreshToken: data.refreshToken,
        deviceId: getDeviceId(),
      });
      navigate('/dashboard');
    } catch (error) {
      setMessage('Unable to reach the server.');
    }
  };

  return (
    <main className="page page-auth">
      <motion.div
        initial={{ opacity: 0, x: 20 }}
        animate={{ opacity: 1, x: 0 }}
        transition={{ duration: 0.45 }}
        className="auth-panel"
      >
        <div className="panel-header">
          <h1>Welcome back</h1>
          <p>Sign in to SyncVault and continue syncing your files.</p>
        </div>

        <form className="auth-form" onSubmit={handleLogin}>
          <label>
            <span>Email</span>
            <div className="input-group">
              <FiMail />
              <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
            </div>
          </label>

          <label>
            <span>Password</span>
            <div className="input-group">
              <FiLock />
              <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
            </div>
          </label>

          <button className="button button-primary" type="submit">Sign in</button>
          <div className="auth-message">{message}</div>
        </form>

        <div className="panel-footer">
          <p>New to SyncVault? <Link to="/register">Create account</Link></p>
        </div>
      </motion.div>
    </main>
  );
}
