/** Check that 2 dates are the same */
const sameDate = (dateA: Date, dateB: Date): boolean => {
  return dateA.getTime() === dateB.getTime();
};

/** Check that a date is the same or earlier than other */
const earlyOrSameDate = (dateA: Date, dateB: Date): boolean => {
  return dateA.getTime() <= dateB.getTime();
};

/** Check that a date is the same or later than other */
const lateOrSameDate = (dateA: Date, dateB: Date): boolean => {
  return dateA.getTime() >= dateB.getTime();
};

export { earlyOrSameDate, lateOrSameDate, sameDate };
