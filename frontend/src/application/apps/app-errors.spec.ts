import { isZipFileName } from './app-errors';

describe('isZipFileName', () => {
  it('given a zip file name in capitals when checked then it is a zip', () => {
    const zip = isZipFileName('CLOCK.ZIP');

    expect(zip).toBe(true);
  });

  it('given another extension when checked then it is not a zip', () => {
    const zip = isZipFileName('clock.tar');

    expect(zip).toBe(false);
  });
});
