import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  // 1. Get the user object from local storage
  const userString = localStorage.getItem('user');
  
  if (userString) {
    const user = JSON.parse(userString);
    
    // 2. If a token exists, clone the request and attach the Authorization header
    if (user.token) {
      const clonedReq = req.clone({
        setHeaders: {
          Authorization: `Bearer ${user.token}`
        }
      });
      return next(clonedReq);
    }
  }

  // 3. If no token, send the request as normal
  return next(req);
};