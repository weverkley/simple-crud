import { HttpInterceptorFn } from '@angular/common/http';
import { environment } from '../../../environments/environment';

export const apiBaseUrlInterceptor: HttpInterceptorFn = (req, next) => {
  if (req.url.startsWith('http://') || req.url.startsWith('https://')) {
    return next(req);
  }

  const apiUrl = environment.apiUrl.replace(/\/$/, '');
  const normalizedUrl = req.url.startsWith('/') ? req.url : `/${req.url}`;
  return next(req.clone({ url: `${apiUrl}${normalizedUrl}` }));
};
