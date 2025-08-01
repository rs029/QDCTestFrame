# Coupons Module – BDD Test Scenarios (QDC)

---

## Scenario 1: Create a Flat Discount Coupon

**Given** a superadmin is logged into the CRM  
**When** they create a coupon with a ₹50 flat discount and assign it to Store ID 101  
**Then** the coupon should appear in the store’s coupon list  
**And** the coupon status should be marked as "Active"

---

## Scenario 2: Apply Flat Coupon During Booking

**Given** a store user is creating a booking worth ₹500  
**When** they apply a valid ₹50 flat coupon  
**Then** the final payable amount should be ₹450  
**And** the coupon usage should be logged in the system

---

## Scenario 3: Apply Percentage-Based Coupon

**Given** a store user creates a booking worth ₹1000  
**When** they apply a valid 10% coupon  
**Then** the discount should be ₹100  
**And** the final amount should be ₹900

---

## Scenario 4: Reject Expired Coupon

**Given** a coupon that expired on July 10  
**When** a store user tries to apply it on July 17  
**Then** the system should reject the coupon  
**And** show a message "Coupon has expired"

---

## Scenario 5: Apply Coupon to Weight-Based Booking

**Given** a booking is created for 4 kg of laundry at ₹100/kg  
**When** a ₹50 flat coupon is applied  
**Then** the total booking amount should reduce from ₹400 to ₹350

---

## Scenario 6: One-Time Coupon Reuse Attempt

**Given** a coupon is configured as one-time use per customer  
**And** a customer has already redeemed it once  
**When** they try to use it again  
**Then** the system should reject the coupon  
**And** show a message "Coupon already used"

---

## Scenario 7: Coupon Not Applicable Due to Min Order

**Given** a coupon is valid only for orders above ₹300  
**When** a user tries to apply it on a ₹250 booking  
**Then** the system should not apply the coupon  
**And** show a message "Minimum order amount not met"

---

## Scenario 8: Deactivated Coupon Should Not Be Usable

**Given** a coupon is marked as inactive by the superadmin  
**When** a store or customer tries to apply it  
**Then** the coupon should not apply  
**And** the system should show "Coupon is not active"

---

## Scenario 9: Apply Coupon via Customer App (COD)

**Given** a customer is logged into the mobile app  
**When** they add a booking worth ₹800 and apply a valid 10% coupon  
**Then** the final amount should be ₹720  
**And** the coupon redemption should be logged in CRM

---

## Scenario 10: Coupon Usage Tracking in Reports

**Given** a store has processed multiple bookings with coupons  
**When** the superadmin views the coupon usage report  
**Then** all redemption logs should appear accurately with booking IDs and discount amounts
