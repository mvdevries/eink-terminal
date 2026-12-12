const target = process.env['services__api__http__0'] ?? 'http://localhost:5080';

const entry = {
  target,
  secure: false,
  changeOrigin: false,
  ws: false,
  logLevel: 'warn',
};

export default {
  '/mgmt': entry,
  '/api': entry,
};
