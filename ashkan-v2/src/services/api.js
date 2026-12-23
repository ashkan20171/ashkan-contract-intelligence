const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || '';

export class ApiError extends Error {
  constructor(message, status = 0) { super(message); this.name = 'ApiError'; this.status = status; }
}

export async function apiRequest(path, { token, ...options } = {}) {
  let response;
  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      ...options,
      headers: { 'Content-Type': 'application/json', ...(token ? { Authorization: `Bearer ${token}` } : {}), ...options.headers },
    });
  } catch (error) {
    throw new ApiError('ارتباط شبکه با API برقرار نشد. ابتدا سرویس ASP.NET Core را اجرا کنید و نشانی https://localhost:7001/health را بررسی کنید.', 0);
  }
  const body = await response.json().catch(() => ({}));
  if (!response.ok) throw new ApiError(body.error || `درخواست ناموفق بود (${response.status})`, response.status);
  if (response.status === 204) return null;
  return body;
}

export const contractsApi = {
  list: token => apiRequest('/api/contracts', { token }),
  create: (token, payload) => apiRequest('/api/contracts', { token, method: 'POST', body: JSON.stringify(payload) }),
};

export const authApi = {
  login: credentials => apiRequest('/api/auth/login', { method: 'POST', body: JSON.stringify(credentials) }),
  me: token => apiRequest('/api/me', { token }),
};
