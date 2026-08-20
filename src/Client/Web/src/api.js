const STORAGE_KEY = 'syncvault_auth';

function buildHeaders(token, body) {
  const headers = {};
  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }
  if (body !== undefined) {
    headers['Content-Type'] = 'application/json';
  }
  return headers;
}

async function request(endpoint, options = {}) {
  const response = await fetch(endpoint, {
    ...options,
    headers: {
      ...buildHeaders(options.token, options.body),
      ...options.headers,
    },
  });

  if (response.status === 204) {
    return null;
  }

  const payload = await response.json();
  if (!response.ok) {
    throw new Error(payload?.message || 'API request failed');
  }

  return payload;
}

export function getDeviceId() {
  if (typeof window === 'undefined') {
    return null;
  }

  const key = 'syncvault_device_id';
  let deviceId = localStorage.getItem(key);
  if (!deviceId) {
    deviceId = crypto.randomUUID();
    localStorage.setItem(key, deviceId);
  }

  return deviceId;
}

export async function login(email, password, deviceId) {
  return request('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ email, password, deviceId }),
  });
}

export async function register(email, username, password) {
  return request('/api/auth/register', {
    method: 'POST',
    body: JSON.stringify({ email, username, password }),
  });
}

export async function getPendingJobs(deviceId, token) {
  return request(`/api/sync/pending?deviceId=${deviceId}`, {
    method: 'GET',
    token,
  });
}

export async function getUserFolders(userId, token) {
  return request(`/api/syncfolders/user/${userId}`, {
    method: 'GET',
    token,
  });
}

export async function createFolder(userId, name, relativePath, token) {
  return request('/api/syncfolders', {
    method: 'POST',
    token,
    body: JSON.stringify({ userId, name, relativePath }),
  });
}

export async function getUserDevices(userId, token) {
  return request(`/api/devices/user/${userId}`, {
    method: 'GET',
    token,
  });
}

export async function getDeviceSubscriptions(deviceId, token) {
  return request(`/api/syncfolders/device/${deviceId}/subscriptions`, {
    method: 'GET',
    token,
  });
}

export async function registerDevice(userId, name, deviceIdentifier, operatingSystem, token) {
  return request('/api/devices', {
    method: 'POST',
    token,
    body: JSON.stringify({ userId, name, deviceIdentifier, operatingSystem }),
  });
}

export async function subscribeFolder(userId, syncFolderId, deviceId, localPath, token) {
  return request(`/api/syncfolders/${syncFolderId}/subscribe`, {
    method: 'POST',
    token,
    body: JSON.stringify({ userId, deviceId, localPath }),
  });
}

export async function renameDevice(userId, deviceId, newName, token) {
  return request(`/api/devices/${deviceId}/rename`, {
    method: 'PUT',
    token,
    body: JSON.stringify({ userId, newName }),
  });
}

export async function deactivateDevice(userId, deviceId, token) {
  return request(`/api/devices/${deviceId}`, {
    method: 'DELETE',
    token,
    headers: {},
    body: JSON.stringify({ userId }),
  });
}
