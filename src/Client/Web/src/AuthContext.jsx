import { createContext, useEffect, useMemo, useState } from 'react';

const STORAGE_KEY = 'syncvault_auth';
const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [auth, setAuth] = useState(() => {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      return raw ? JSON.parse(raw) : null;
    } catch {
      return null;
    }
  });

  useEffect(() => {
    if (auth) {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(auth));
    } else {
      localStorage.removeItem(STORAGE_KEY);
    }
  }, [auth]);

  const value = useMemo(
    () => ({
      auth,
      login(authData) {
        setAuth(authData);
      },
      logout() {
        setAuth(null);
      },
      isAuthenticated: Boolean(auth && auth.accessToken),
      getAccessToken() {
        return auth?.accessToken ?? null;
      },
      getUserId() {
        return auth?.userId ?? null;
      },
      getDeviceId() {
        return auth?.deviceId ?? null;
      },
    }),
    [auth]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export default AuthContext;
