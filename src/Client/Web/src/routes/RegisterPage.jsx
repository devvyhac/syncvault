import { useState } from 'react';
import { motion } from 'framer-motion';
import { Link, useNavigate } from 'react-router-dom';
import { FiUser, FiMail, FiLock } from 'react-icons/fi';
import { register } from '../api.js';

export function RegisterPage() {
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [message, setMessage] = useState('');

  const handleRegister = async (event) => {
    event.preventDefault();
    setMessage('Creating account...');
    try {
      await register(email, username, password);
      setMessage('Account created! Redirecting to login...');
      setTimeout(() => navigate('/login'), 1200);
    } catch (error) {
      setMessage(error.message || 'Unable to reach the server.');
    }
  };

  return (
    <main className="page page-auth">
      <motion.div
        initial={{ opacity: 0, x: -20 }}
        animate={{ opacity: 1, x: 0 }}
        transition={{ duration: 0.45 }}
        className="auth-panel"
      >
        <div className="panel-header">
          <h1>Create your account</h1>
          <p>Register and start syncing your files with SyncVault.</p>
        </div>

        <form className="auth-form" onSubmit={handleRegister}>
          <label>
            <span>Email</span>
            <div className="input-group">
              <FiMail />
              <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
            </div>
          </label>

          <label>
            <span>Username</span>
            <div className="input-group">
              <FiUser />
              <input value={username} onChange={(e) => setUsername(e.target.value)} required />
            </div>
          </label>

          <label>
            <span>Password</span>
            <div className="input-group">
              <FiLock />
              <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
            </div>
          </label>

          <button className="button button-primary" type="submit">Create account</button>
          <div className="auth-message">{message}</div>
        </form>

        <div className="panel-footer">
          <p>Already have an account? <Link to="/login">Sign in</Link></p>
        </div>
      </motion.div>
    </main>
  );
}
