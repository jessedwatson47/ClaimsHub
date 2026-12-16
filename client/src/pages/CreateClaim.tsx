import {useForm} from "react-hook-form";
import {zodResolver} from "@hookform/resolvers/zod";
import {z} from "zod";
import {useState, useEffect} from "react";
import PolicyCard from "../components/PolicyCard/PolicyCard";
import type {Policy} from "../types/policy";
const dbUrl = import.meta.env.VITE_API_URL;

const claimSchema = z.object({
  firstName: z.string(),
  lastName: z.string(),
  email: z.string().email("Invalid email address"),
  occurredAt: z.coerce.date(),
  policyId: z.coerce.number(),
});

type CreateClaimDto = z.infer<typeof claimSchema>;

function CreateClaim() {
  const [policyData, setPolicyData] = useState<Policy[] | null>(null);
  console.log(policyData);
  useEffect(() => {
    const fetchPolicyData = async () => {
      try {
        const res = await fetch(`${dbUrl}/policy/all`);
        if (res.ok) {
          const data = await res.json();
          console.log(data);
          setPolicyData(data);
        } else {
          console.log("Error fetching data:", res.status);
        }
      } catch (e) {
        console.error(e);
      }
    };
    fetchPolicyData();
  }, []);

  const {
    register,
    handleSubmit,
    formState: {errors, isSubmitting},
  } = useForm({
    resolver: zodResolver(claimSchema),
  });

  const onSubmit = async (data: CreateClaimDto) => {
    await fetch(`${dbUrl}/claim`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(data),
    });
    console.log("Form submitted: ", data);
  };

  return (
    <div className="flex flex-col items-center gap-4 p-8">
      <h1 className="text-2xl text-primary font-semibold">Enter incident details</h1>
      <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-2 bg-accent w-fit p-4 border border-accent2/50 shadow-lg [&_label]:font-medium [&_label]:text-lg  [&_input]:">
        <label>First Name</label>
        <input {...register("firstName")} />
        {errors.firstName && <p className="text-red-500">{errors.firstName.message}</p>}

        <label>Last Name</label>
        <input {...register("lastName")} />
        {errors.lastName && <p className="text-red-500">{errors.lastName.message}</p>}

        <label>Email</label>
        <input {...register("email")} />
        {errors.email && <p className="text-red-500">{errors.email.message}</p>}

        <label>Date & Time</label>
        <input {...register("occurredAt")} type="datetime-local" />
        {errors.occurredAt && <p className="text-red-500">{errors.occurredAt.message}</p>}

        <label>Policy</label>
        {policyData == null ? "Loading Policy Data..." : policyData.map((p) => <PolicyCard key={p.policyId} policy={p} registration={register("policyId")} />)}
        {errors.policyId && <p className="text-red-500">{errors.policyId.message}</p>}
        <button type="submit" className="button w-full! mt-4 cursor-pointer disabled:bg-red-500" disabled={isSubmitting}>
          Submit
        </button>
      </form>
    </div>
  );
}

export default CreateClaim;
