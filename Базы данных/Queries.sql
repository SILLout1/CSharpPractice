select name, total_amount
from customers join bookings
on customers.id = bookings.customer_id;




select customer_id,count(*) as booking_count,
	sum(seats_count) as total_seats,
	sum(total_amount) as total_amount
from bookings group by customer_id;




delete from bookings
where is_paid = FALSE;



update movies
set ticket_price = 600
where id = 1;



select * from movies
where is_active = TRUE and ticket_price >= 400
order by ticket_price desc;



