const dbUrl = import.meta.env.VITE_API_URL;
// Fetch wrapper. It centralizes the dbUrl so we can remove from other files and includes credentials.
export const apiFetch = async (endpoint: string, options: RequestInit = {}) => {
  return await fetch(`${dbUrl}${endpoint}`, {
    credentials: "include",
    ...options,
  });
};
