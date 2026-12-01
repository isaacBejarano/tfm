/** Auto height for CDK virtual scroll till reached a datasource min Length. */
const cdkAutoHeight = (
  datasource: any[],
  maxLenght: number,
  maxHeight: number,
  height: number,
): number => {
  return datasource.length > maxLenght ? maxHeight : datasource.length * height; // 60px height inc. margin
};

export { cdkAutoHeight };
