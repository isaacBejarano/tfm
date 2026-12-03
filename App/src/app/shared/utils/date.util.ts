/** Check that 2 dates are the same */
const sameDateTime = (dateA: Date, dateB: Date): boolean => {
  return dateA.getTime() === dateB.getTime();
};

/** Check that a date is the same or earlier than other */
const earlyOrSameDateTime = (dateA: Date, dateB: Date): boolean => {
  return dateA.getTime() <= dateB.getTime();
};

/** Check that a date is the same or later than other */
const lateOrSameDateTime = (dateA: Date, dateB: Date): boolean => {
  return dateA.getTime() >= dateB.getTime();
};

export { earlyOrSameDateTime, lateOrSameDateTime, sameDateTime };
